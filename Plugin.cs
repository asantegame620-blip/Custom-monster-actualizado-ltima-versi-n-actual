using System.Text.Json;
using Terraria;
using TerrariaApi.Server;
using TShockAPI;
using TShockAPI.Hooks;

namespace CustomMonsters;

[ApiVersion(2, 1)]
public class CustomMonstersPlugin : TerrariaPlugin
{
    public override string Name => "CustomMonsters";
    public override string Author => "Custom";
    public override string Description => "Modifica estadisticas de monstruos y jefes";
    public override Version Version => new(1, 0, 0);

    private static string ConfigPath => Path.Combine(TShock.SavePath, "CustomMonsters.json");
    private static ConfigData Config = new();

    public CustomMonstersPlugin(Main game) : base(game) { }

    public override void Initialize()
    {
        LoadConfig();
        ServerApi.Hooks.NpcSpawn.Register(this, OnNpcSpawn);
        GeneralHooks.ReloadEvent += OnReload;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ServerApi.Hooks.NpcSpawn.Deregister(this, OnNpcSpawn);
            GeneralHooks.ReloadEvent -= OnReload;
        }
        base.Dispose(disposing);
    }

    private void OnReload(ReloadEventArgs e)
    {
        LoadConfig();
        e.Player.SendSuccessMessage("[CustomMonsters] Configuracion recargada.");
    }

    private void OnNpcSpawn(NpcSpawnEventArgs args)
    {
        if (args.NpcId < 0 || args.NpcId >= Main.maxNPCs) return;
        NPC npc = Main.npc[args.NpcId];
        if (npc == null || !npc.active) return;

        if (Config.Monsters.TryGetValue(npc.netID, out var stats))
        {
            if (stats.MaxLife > 0)
            {
                npc.lifeMax = stats.MaxLife;
                npc.life = stats.MaxLife;
            }
            if (stats.Defense >= 0)
            {
                npc.defense = stats.Defense;
            }
            if (stats.Scale > 0)
            {
                npc.scale = stats.Scale;
            }
            npc.netUpdate = true;
        }
    }

    private static void LoadConfig()
    {
        if (!File.Exists(ConfigPath))
        {
            Config = new ConfigData
            {
                Monsters = new Dictionary<int, MonsterStats>
                {
                    // Ejemplo: ID 4 = Ojo de Cthulhu
                    { 4, new MonsterStats { MaxLife = 15000, Defense = 20, Scale = 1.2f } }
                }
            };
            File.WriteAllText(ConfigPath, JsonSerializer.Serialize(Config, new JsonSerializerOptions { WriteIndented = true }));
        }
        else
        {
            Config = JsonSerializer.Deserialize<ConfigData>(File.ReadAllText(ConfigPath)) ?? new ConfigData();
        }
    }
}

public class ConfigData
{
    public Dictionary<int, MonsterStats> Monsters { get; set; } = new();
}

public class MonsterStats
{
    public int MaxLife { get; set; } = 0;
    public int Defense { get; set; } = -1;
    public float Scale { get; set; } = 1.0f;
}
