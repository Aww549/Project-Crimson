using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

/// <summary>
/// Photographs a model the way players see it, with the Mobile render settings: close-ups, silhouette, the real 9:16 view,
/// grayscale and three kinds of color vision, and measures how far it stands out from the road of every biome.
/// Writes to ArtReview/ beside Assets, and changes nothing in the project.
/// </summary>
public static class ArtReview
{
    private const string FOLDER = "ArtReview/";
    private const int WIDE = 540, TALL = 960;
    private const float UPPER_SHARE = 0.6f; // Boots are dark on purpose.

    /// <summary>The warm filter on the sun in SampleScene. It tints every look.</summary>
    public const float SUN_KELVIN = 5000f;

    /// <summary>
    /// A model on the road: which prefab, how high its root stands, and which way it faces. A mesh replaces the one in the
    /// prefab. The leader has no prefab.
    /// </summary>
    public struct Subject
    {
        public string name, prefab;
        /// <summary>For a Specialist: whose head it is, and on what kind of body.</summary>
        public string person;
        public SpecialistClass kind;
        public int tier;
        public Mesh mesh;
        public float rootY;
        public bool isSquad;
    }

    public static readonly Subject SHAMBLER = Shambler(0), HEAVY = Heavy(Horde.Roadblock), SPITTER = Spitter(Horde.Roadblock);

    public static Subject Shambler(int look, Horde horde = Horde.Roadblock) => Zombie("Shambler_" + look, "Zombie", 1f, horde);

    public static Subject Runner(int look, Horde horde = Horde.Roadblock) => Zombie("Runner_" + look, "RunnerZombie_Prefab", 0.96f, horde);

    public static Subject Heavy(Horde horde) => Zombie("Heavy", "HeavyZombie_Prefab", 1.3f, horde);

    // The first three hordes have none of their own.
    public static Subject Spitter(Horde horde) => Zombie("Spitter", "SpitterZombie_Prefab", 1f, horde < Horde.Siren ? Horde.Roadblock : horde);

    private static Subject Zombie(string name, string prefab, float rootY, Horde horde)
    {
        if (horde != Horde.Roadblock) name = $"{horde}_{name}";
        return new Subject { name = name, prefab = $"Assets/Prefabs/{prefab}.prefab", mesh = AssetDatabase.LoadAssetAtPath<Mesh>($"Assets/Prefabs/Figures/{name}.asset"), rootY = rootY };
    }

    public static List<Subject> Zombies(Horde horde = Horde.Roadblock)
    {
        var zombies = new List<Subject>();
        for (int look = 0; look < ZombieArt.SHAMBLERS; look++) zombies.Add(Shambler(look, horde));
        for (int look = 0; look < ZombieArt.RUNNERS; look++) zombies.Add(Runner(look, horde));
        zombies.Add(Heavy(horde));
        zombies.Add(Spitter(horde));
        return zombies;
    }
    private static FigureLibrary Library => AssetDatabase.LoadAssetAtPath<FigureLibrary>("Assets/Resources/FigureLibrary.asset");

    public static Subject Leader(int rank, bool isFemale = PlayerVisuals.IS_LEADER_FEMALE) => new Subject { name = $"Leader{rank}{(isFemale ? "F" : "M")}", mesh = Library.Leader(rank, isFemale), rootY = 0.5f, isSquad = true };

    public static Subject Rifleman(int rank, int look) => new Subject { name = $"Rifleman{rank}_{look}", prefab = "Assets/Prefabs/Survivor_Prefab_New.prefab", mesh = Library.riflemen[rank - 1].people[look], rootY = 0.5f, isSquad = true };

    // Somebody else for every body, so a lineup shows many people.
    public static Subject Specialist(SpecialistClass kind, int tier, bool isFemale) => Specialist(kind, tier, PeopleArt.Names.Where(name => PeopleArt.IsFemale(name) == isFemale).ElementAt((int)kind * 7 + tier * 2 + 1));

    public static Subject Specialist(SpecialistClass kind, int tier, string person)
    {
        bool isFemale = PeopleArt.IsFemale(person);
        return new Subject { name = $"{kind}{tier}{(isFemale ? "F" : "M")}", prefab = $"Assets/Prefabs/Specialist_{kind}.prefab", mesh = Library.Specialist(kind, tier, isFemale), isSquad = true, person = person, kind = kind, tier = tier };
    }

    public static Subject Stranded(bool isFemale) => new Subject { name = "Stranded" + (isFemale ? "F" : "M"), prefab = "Assets/Prefabs/HelplessSurvivor_Prefab.prefab", mesh = Library.Stranded(isFemale), rootY = 1f };

    public static List<Subject> People()
    {
        var people = new List<Subject>();
        for (int rank = 1; rank <= Library.riflemen.Length; rank++)
        {
            people.Add(Leader(rank, true));
            people.Add(Leader(rank, false));
            for (int look = 0; look < Library.riflemen[rank - 1].people.Length; look++) people.Add(Rifleman(rank, look));
        }
        foreach (SpecialistClass kind in Enum.GetValues(typeof(SpecialistClass)))
        {
            for (int tier = 1; tier <= SpecialistRules.TOP_TIER; tier++)
            {
                people.Add(Specialist(kind, tier, false));
                people.Add(Specialist(kind, tier, true));
            }
        }
        people.Add(Stranded(false));
        people.Add(Stranded(true));
        return people;
    }

    private static readonly string[] BIOMES = { "Outskirts", "Industrial", "IndustrialDusk", "CheckpointRow", "Wards", "GroundZero" };

    [MenuItem("The Last Mile/Art/Review Models")]
    private static void ReviewAll() => Debug.Log(Run("now"));

    public static string Run(string label, string pipeline = "Mobile")
    {
        var report = new StringBuilder(pipeline + "\n");
        Directory.CreateDirectory(FOLDER);
        // Not by quality level: while Windows is the build target, Unity ignores the phone levels.
        RenderPipelineAsset own = QualitySettings.renderPipeline;
        QualitySettings.renderPipeline = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>($"Assets/Settings/{pipeline}_RPAsset.asset");
        try
        {
            List<Subject> subjects = People();
            foreach (Horde horde in Enum.GetValues(typeof(Horde))) subjects.AddRange(Zombies(horde));
            foreach (Subject subject in new[] { Leader(1), Rifleman(1, 0), SHAMBLER, Runner(0), HEAVY, SPITTER }) Sheet(subject, label, report);
            Lineups(label);
            Table(subjects, report);
            Sectors(label);
        }
        finally
        {
            QualitySettings.renderPipeline = own;
        }
        File.WriteAllText(FOLDER + label + "_contrast.txt", report.ToString());
        return report.ToString();
    }

    // Sheets
    #region
    private static void Sheet(Subject subject, string label, StringBuilder report)
    {
        BiomeLook biome = Biome("Outskirts").Look(5);
        var tiles = new List<Texture2D>();
        using (var set = new Stage(biome))
        {
            GameObject model = set.Add(subject, Vector3.zero);
            foreach (MeshFilter filter in model.GetComponentsInChildren<MeshFilter>())
            {
                report.AppendLine($"{subject.name}: {filter.sharedMesh.name}, {filter.sharedMesh.GetIndexCount(0) / 3} triangles, {filter.GetComponent<Renderer>().sharedMaterials.Length} material(s)");
            }
            float front = subject.isSquad ? 1f : -1f;
            set.Look(new Vector3(1.9f, 1.9f, 2.6f * front), new Vector3(0f, 1f, 0f), 46f);
            tiles.Add(set.Shoot(WIDE, TALL));
            set.Look(new Vector3(-1.6f, 2.6f, -2.8f * front), new Vector3(0f, 1f, 0f), 46f);
            tiles.Add(set.Shoot(WIDE, TALL));
            tiles.Add(set.Silhouette(model));
        }
        Texture2D game = GameView(biome, 5);
        tiles.Add(game);
        tiles.Add(Recolor(game, color => { float grey = Vector3.Dot(color, new Vector3(0.2126f, 0.7152f, 0.0722f)); return new Vector3(grey, grey, grey); }));
        foreach (Matrix4x4 vision in VISIONS) tiles.Add(Recolor(game, color => vision.MultiplyVector(color)));
        Save(tiles, 4, $"{subject.name}_{label}");
    }

    /// <summary>Everyone from behind, from the front and as a silhouette, one sheet for each group.</summary>
    public static void Lineups(string label)
    {
        var leaders = new List<Subject>();
        foreach (bool isFemale in new[] { true, false })
        for (int rank = 1; rank <= Library.riflemen.Length; rank++) leaders.Add(Leader(rank, isFemale));
        Lineup(leaders, "Leader_" + label);
        for (int rank = 1; rank <= Library.riflemen.Length; rank++)
        {
            var group = new List<Subject> { Leader(rank) };
            for (int look = 0; look < Library.riflemen[rank - 1].people.Length; look++) group.Add(Rifleman(rank, look));
            Lineup(group, $"Rank{rank}_{label}");
        }
        foreach (SpecialistClass kind in Enum.GetValues(typeof(SpecialistClass)))
        {
            var group = new List<Subject>();
            foreach (bool isFemale in new[] { false, true })
            for (int tier = 1; tier <= SpecialistRules.TOP_TIER; tier++) group.Add(Specialist(kind, tier, isFemale));
            Lineup(group, $"{kind}_{label}");
        }
        Lineup(new List<Subject> { Stranded(false), Stranded(true), SHAMBLER, Rifleman(1, 5) }, "Stranded_" + label);
        ZombieLineups(label);
    }

    /// <summary>The dead: the four kinds of every horde, and Shamblers between the civilians of Rank 1.</summary>
    public static void ZombieLineups(string label)
    {
        foreach (Horde horde in Enum.GetValues(typeof(Horde))) HordeLineup(horde, label);
        var mixed = new List<Subject>();
        for (int i = 0; i < 4; i++) mixed.AddRange(new[] { Shambler(i % ZombieArt.SHAMBLERS), Rifleman(1, i) });
        Lineup(mixed, "ZombiesAndRank1_" + label);
    }

    public static void HordeLineup(Horde horde, string label) => Lineup(new List<Subject> { Leader(1), Shambler(1, horde), Runner(0, horde), Spitter(horde), Heavy(horde) }, $"{horde}_{label}", 2.3f);

    public static void Lineup(List<Subject> group, string name, float apart = 1.35f)
    {
        const int WIDTH = 1500, HEIGHT = 560;
        var rows = new List<Texture2D>();
        using (var set = new Stage(Biome("Outskirts").Look(2), 2))
        {
            var models = new List<GameObject>();
            for (int i = 0; i < group.Count; i++) models.Add(set.Add(group[i], new Vector3((i - (group.Count - 1) * 0.5f) * apart, 0f, 0f)));
            float back = Mathf.Max(4f, group.Count * apart * 0.62f);
            // The game's own angle, then the front.
            set.Look(new Vector3(0f, 1f + back * 0.62f, -back), new Vector3(0f, 0.95f, 0f), 34f);
            rows.Add(set.Shoot(WIDTH, HEIGHT));
            rows.Add(set.Silhouette(models, WIDTH, HEIGHT));
            set.Look(new Vector3(0f, 1.8f, back * 1.15f), new Vector3(0f, 0.95f, 0f), 34f);
            rows.Add(set.Shoot(WIDTH, HEIGHT));
        }
        var sheet = new Texture2D(WIDTH, HEIGHT * rows.Count, TextureFormat.RGB24, false);
        for (int i = 0; i < rows.Count; i++)
        {
            sheet.SetPixels(0, (rows.Count - 1 - i) * HEIGHT, WIDTH, HEIGHT, rows[i].GetPixels());
            UnityEngine.Object.DestroyImmediate(rows[i]);
        }
        Directory.CreateDirectory(FOLDER);
        File.WriteAllBytes(FOLDER + "Lineup_" + name + ".png", sheet.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(sheet);
    }

    // The hero
    #region
    /// <summary>The shield ahead of the squad as the player sees it, on a bright, a foggy and a dark road. </summary>
    public static void Shields(string label)
    {
        const int W = 640, H = 620;
        (string biome, int stage)[] roads = { ("Outskirts", 2), ("Industrial", 7), ("IndustrialDusk", 12) };
        var tiles = new List<Texture2D>();
        foreach ((string biome, int stage) in roads)
        {
            using var set = new Stage(Biome(biome).Look(stage), stage);
            Vector3 center = new Vector3(-2.5f, 0f, 0f);
            set.Squad(stage <= 5 ? 1 : 2, 3, 2, center);
            set.Place("Assets/Prefabs/Shield_Visual.prefab", center + Vector3.forward * ShieldWall.DISTANCE);
            set.Add(Shambler(1), new Vector3(-2.2f, 0f, 5.5f));
            set.GameCamera();
            tiles.Add(Crop(set.Shoot(1080, 1920), new RectInt(40, 330, W, H)));
        }
        Tiles(tiles, roads.Length, W, H, "Shield_" + label);
    }

    /// <summary>All four Ranks: running, then with the pistol up from behind, from the front, and halfway there.</summary>
    public static void Raised(string label)
    {
        const int W = 420, H = 560;
        var tiles = new List<Texture2D>();
        for (int row = 0; row < 4; row++)
        for (int rank = 1; rank <= 4; rank++)
        {
            using var set = new Stage(Biome("Outskirts").Look(2), 2);
            if (row == 0) set.Add(Leader(rank), Vector3.zero);
            else set.Hero(rank, Vector3.zero, row == 3 ? 0.5f : 1f);
            bool isFront = row == 2;
            set.Look(new Vector3(isFront ? 1.2f : -0.7f, 2.4f, isFront ? 5.2f : -5.2f), new Vector3(0f, 1.12f, 0f), 27f);
            tiles.Add(set.Shoot(W, H));
        }
        Tiles(tiles, 4, W, H, "Raised_" + label);
    }

    /// <summary>Everything the hero does on the way home, close up, then the open back of every vehicle.</summary>
    public static void Riding(string label)
    {
        const int W = 420, H = 460;
        string[] vehicles = { "CampPickup", "FuelTanker", "WorkTruck", "MedicineTruck", "ArmoredAmbulance" };
        var tiles = new List<Texture2D>();
        for (int beat = 0; beat < MenuHero.Beats; beat++)
        {
            using var set = new Stage(Biome("Outskirts").Look(5), 5);
            Vector3 door = set.Ride("WorkTruck", 2, beat);
            set.Look(new Vector3(0f, 2.3f, door.z - 5f), new Vector3(0f, door.y + 0.45f, door.z), 22f);
            tiles.Add(set.Shoot(W, H));
        }
        for (int i = 0; i < vehicles.Length; i++)
        {
            using var set = new Stage(Biome("Outskirts").Look(5), 5);
            Vector3 door = set.Ride(vehicles[i], Mathf.Min(i + 1, 4));
            set.Look(new Vector3(-1f, 2.3f, door.z - 7f), new Vector3(0f, 1.1f, door.z), 24f);
            tiles.Add(set.Shoot(W, H));
        }
        Tiles(tiles, 6, W, H, "Riding_" + label);
    }

    private static Texture2D Crop(Texture2D from, RectInt area)
    {
        var part = new Texture2D(area.width, area.height, TextureFormat.RGB24, false);
        part.SetPixels(from.GetPixels(area.x, area.y, area.width, area.height));
        UnityEngine.Object.DestroyImmediate(from);
        return part;
    }

    private static void Tiles(List<Texture2D> tiles, int columns, int wide, int tall, string name)
    {
        int rows = (tiles.Count + columns - 1) / columns;
        var sheet = new Texture2D(columns * wide, rows * tall, TextureFormat.RGB24, false);
        for (int i = 0; i < tiles.Count; i++)
        {
            sheet.SetPixels(i % columns * wide, (rows - 1 - i / columns) * tall, wide, tall, tiles[i].GetPixels());
            UnityEngine.Object.DestroyImmediate(tiles[i]);
        }
        Directory.CreateDirectory(FOLDER);
        File.WriteAllBytes(FOLDER + name + ".png", sheet.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(sheet);
    }
    #endregion

    /// <summary>
    /// One boss on its own stage: close up from the front and the back, as a silhouette and open, then in the real view at the
    /// distance it holds: walking, winding up halfway through the warning, open, and the warning again in gray.
    /// </summary>
    public static void Boss(string prefab, int stage, string biomeName, string label)
    {
        RenderPipelineAsset own = QualitySettings.renderPipeline;
        QualitySettings.renderPipeline = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
        try
        {
            BiomeLook look = Biome(biomeName).Look(stage);
            var tiles = new List<Texture2D>();
            using (var set = new Stage(look, stage))
            {
                GameObject boss = set.Boss(prefab, new Vector3(2.5f, 2f, 28f), BossStance.Walk, FlashState.None, -1f);
                set.Look(new Vector3(5f, 5f, 17.5f), new Vector3(2.4f, 2.7f, 28f), 42f);
                tiles.Add(set.Shoot(WIDE, TALL));
                set.Look(new Vector3(-3.5f, 5.5f, 37f), new Vector3(2.5f, 2.7f, 28f), 42f);
                tiles.Add(set.Shoot(WIDE, TALL));
                set.Look(new Vector3(2.5f, 6f, 16f), new Vector3(2.5f, 2.7f, 28f), 40f);
                tiles.Add(set.Silhouette(boss));
                foreach (BossPose pose in boss.GetComponentsInChildren<BossPose>()) pose.Show(BossStance.Open, 2);
                foreach (HitFlash flash in boss.GetComponentsInChildren<HitFlash>()) flash.SetRest(FlashState.Vulnerable);
                tiles.Add(set.Shoot(WIDE, TALL));
            }
            var states = new List<(BossStance stance, FlashState state, float progress)> { (BossStance.Walk, FlashState.None, -1f) };
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/{prefab}.prefab");
            if (asset.GetComponentInChildren<LaneStrike>(true) != null) states.Add((BossStance.WindUp, FlashState.None, 0.6f));
            if (asset.GetComponent<HazardAttack>() != null) states.Add((BossStance.Throw, FlashState.None, -1f));
            if (asset.GetComponent<ScreamAttack>() != null) states.Add((BossStance.Channel, FlashState.Channeling, -1f));
            if (asset.GetComponent<BarricadeAttack>() != null || asset.GetComponent<WardenAttack>() != null) states.Add((BossStance.Guard, FlashState.Barricaded, -1f));
            states.Add((BossStance.Open, FlashState.Vulnerable, -1f));
            foreach ((BossStance stance, FlashState state, float progress) in states)
            {
                using (var set = new Stage(look, stage))
                {
                    set.Squad(stage <= 5 ? 1 : stage <= 15 ? 2 : 3, 3, 5, new Vector3(-2.5f, 0f, 0f));
                    set.Boss(prefab, new Vector3(progress >= 0f ? -2.5f : 2.5f, 2f, 28f), stance, state, progress);
                    if (stance == BossStance.Throw) set.Hazards(prefab == "Boss_PatientZero" ? "InfectedPool" : "LaneHazard");
                    if (progress < 0f && stance != BossStance.Throw) for (int i = 0; i < 3; i++) set.Add(Shambler(i, (Horde)Mathf.Clamp((stage - 1) / 5, 0, 5)), new Vector3(-2.5f, 0f, 14f + i * 4f));
                    set.GameCamera();
                    tiles.Add(set.Shoot(WIDE, TALL));
                }
            }
            tiles.Add(Recolor(tiles[5], color => { float grey = Vector3.Dot(color, new Vector3(0.2126f, 0.7152f, 0.0722f)); return new Vector3(grey, grey, grey); }));
            Directory.CreateDirectory(FOLDER);
            Save(tiles, 4, $"{prefab}_{label}");
        }
        finally
        {
            QualitySettings.renderPipeline = own;
        }
    }

    /// <summary>
    /// The gates in every state, close up on the first stage given. Then as the player sees them on each stage: untouched, worn
    /// down, locked, and beside a strike warning, with the same views in gray below.
    /// </summary>
    public static void Gates(string label, params int[] stages)
    {
        const string VAULT = "Gate_ScrapVault", MEN = "Gate_AddSurvivors", DAMAGE = "Gate_AddDamage", FAST = "Gate_Overdrive", SHIELD = "Gate_Shield", RESET = "Gate_CooldownReset";
        RenderPipelineAsset own = QualitySettings.renderPipeline;
        QualitySettings.renderPipeline = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
        try
        {
            Directory.CreateDirectory(FOLDER);
            var close = new List<Texture2D>();
            void Close(string prefab, int worn, bool isLocked = false)
            {
                using (var set = new Stage(Biome(BIOMES[(stages[0] - 1) / 5]).Look(stages[0]), stages[0]))
                {
                    if (prefab == null) set.Wreck(new Vector3(0f, 0f, 20f), 0.42f);
                    else set.Gate(prefab, new Vector3(0f, 0f, 20f), worn, isLocked);
                    set.Look(new Vector3(2.6f, 6.3f, 10.5f), new Vector3(0f, 1.8f, 20f), 40f);
                    close.Add(set.Shoot(WIDE, TALL));
                }
            }
            for (int worn = 0; worn < 4; worn++) Close(VAULT, worn);
            Close(null, 0);
            Close(FAST, 0);
            Close(SHIELD, 0);
            Close(RESET, 0);
            Save(close, 8, $"Gates_CloseA_{label}");
            close = new List<Texture2D>();
            for (int worn = 0; worn < 3; worn++) Close(MEN, worn);
            for (int worn = 0; worn < 3; worn++) Close(DAMAGE, worn);
            Save(close, 6, $"Gates_CloseB_{label}");
            close = new List<Texture2D>();
            foreach (string prefab in new[] { VAULT, FAST, SHIELD, RESET, MEN, DAMAGE }) Close(prefab, 0, true);
            Save(close, 6, $"Gates_Locked_{label}");

            foreach (int stage in stages)
            {
                BiomeLook look = Biome(BIOMES[(stage - 1) / 5]).Look(stage);
                var game = new List<Texture2D>();
                for (int view = 0; view < 6; view++)
                {
                    using (var set = new Stage(look, stage))
                    {
                        set.Squad(stage <= 5 ? 1 : stage <= 15 ? 2 : 3, 3, 5, new Vector3(-2.5f, 0f, 0f));
                        int worn = view == 2 ? 1 : 0;
                        if (view == 3)
                        {
                            set.Gate(FAST, new Vector3(2.5f, 0f, 16f));
                            set.Gate(VAULT, new Vector3(-2.5f, 0f, 16f));
                            set.Boss("Boss_Roadblock", new Vector3(-2.5f, 2f, 38f), BossStance.WindUp, FlashState.None, 0.6f);
                        }
                        else if (view == 5)
                        {
                            set.Gate(SHIELD, new Vector3(-2.5f, 0f, 16f));
                            set.Gate(RESET, new Vector3(2.5f, 0f, 16f));
                            set.Gate(RESET, new Vector3(-2.5f, 0f, 42f));
                            set.Gate(FAST, new Vector3(2.5f, 0f, 42f));
                            set.Gate(DAMAGE, new Vector3(-2.5f, 0f, 68f));
                            set.Gate(SHIELD, new Vector3(2.5f, 0f, 68f));
                            for (int i = 0; i < 3; i++) set.Place("Assets/Prefabs/ScrapPickup.prefab", new Vector3(2.5f, PrefabHeight("ScrapPickup"), 3f + i * 3f));
                        }
                        else
                        {
                            bool isSwapped = view == 1;
                            set.Gate(isSwapped ? VAULT : MEN, new Vector3(-2.5f, 0f, 16f), worn);
                            set.Gate(isSwapped ? FAST : DAMAGE, new Vector3(2.5f, 0f, 16f), worn, view == 4);
                            set.Gate(isSwapped ? MEN : FAST, new Vector3(-2.5f, 0f, 42f), 0, view == 4);
                            set.Gate(isSwapped ? DAMAGE : VAULT, new Vector3(2.5f, 0f, 42f), worn);
                            set.Gate(isSwapped ? FAST : DAMAGE, new Vector3(-2.5f, 0f, 68f));
                            set.Gate(isSwapped ? VAULT : MEN, new Vector3(2.5f, 0f, 68f), 0, view == 4);
                        }
                        set.GameCamera();
                        game.Add(set.Shoot(WIDE, TALL));
                    }
                }
                foreach (int i in new[] { 0, 1, 5 }) game.Add(Gray(game[i]));
                Save(game, 9, $"Gates_Game{stage}_{label}");
            }
        }
        finally
        {
            QualitySettings.renderPipeline = own;
        }
    }

    /// <summary>Scrap, the grenade, its blast halfway through and the two streaks: close up, then as the player sees them.</summary>
    public static void Props(string label, int stage)
    {
        RenderPipelineAsset own = QualitySettings.renderPipeline;
        QualitySettings.renderPipeline = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
        try
        {
            var tiles = new List<Texture2D>();
            for (int view = 0; view < 6; view++)
            {
                using (var set = new Stage(Biome(BIOMES[(stage - 1) / 5]).Look(stage), stage))
                {
                    if (view == 0 || view == 4) for (int i = 0; i < (view == 0 ? 1 : 4); i++) set.Place("Assets/Prefabs/ScrapPickup.prefab", new Vector3(view == 0 ? 0f : -2.5f, PrefabHeight("ScrapPickup"), 5f + i * 4f));
                    if (view == 1) set.Place("Assets/Prefabs/Grenade.prefab", new Vector3(0f, 0.6f, 5f));
                    if (view == 2 || view >= 4)
                    {
                        float passed = view == 5 ? 0.85f : 0.45f, size = Mathf.Lerp(0.3f, 1f, passed);
                        set.Place("Assets/Prefabs/GrenadeBlast.prefab", new Vector3(view == 2 ? 0f : 2.5f, 0f, 20f)).transform.localScale = new Vector3(4f * size, 2f * size * Mathf.Min(1f, (1f - passed) * 2f), 10f * size);
                    }
                    if (view == 3 || view == 5)
                    {
                        for (int i = 0; i < 2; i++)
                        {
                            string shooter = i == 0 ? "Sniper" : "Engineer";
                            var archetype = AssetDatabase.LoadAssetAtPath<SurvivorArchetype>($"Assets/Resources/SurvivorArchetypes/{shooter}.asset");
                            GameObject streak = set.Place("Assets/Prefabs/ShotTracer.prefab", new Vector3(-3.2f + i * 1.4f, 1f, 14f));
                            streak.transform.localScale = new Vector3(archetype.tracerWidth, archetype.tracerWidth, 24f);
                            streak.GetComponent<Renderer>().sharedMaterial = archetype.tracerMaterial;
                        }
                    }
                    if (view >= 3) set.GameCamera();
                    else if (view == 2) set.Look(new Vector3(3f, 7f, 8f), new Vector3(0f, 1f, 20f), 42f);
                    else set.Look(new Vector3(0.6f, 1.9f, 3f), new Vector3(0f, 0.35f, 5f), 34f);
                    tiles.Add(set.Shoot(WIDE, TALL));
                }
            }
            Directory.CreateDirectory(FOLDER);
            Save(tiles, 6, $"Props_{stage}_{label}");
        }
        finally
        {
            QualitySettings.renderPipeline = own;
        }
    }

    private static float PrefabHeight(string prefab) => AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/{prefab}.prefab").transform.position.y;

    private static Texture2D Gray(Texture2D from)
    {
        Color[] pixels = from.GetPixels();
        for (int i = 0; i < pixels.Length; i++)
        {
            float gray = pixels[i].grayscale;
            pixels[i] = new Color(gray, gray, gray, 1f);
        }
        var to = new Texture2D(from.width, from.height, from.format, false);
        to.SetPixels(pixels);
        to.Apply();
        return to;
    }

    // The squad with ten riflemen and every class, and zombies from 10 to 45 meters ahead in both lanes.
    private static Texture2D GameView(BiomeLook look, int stage)
    {
        using (var set = new Stage(look, stage))
        {
            set.Crowd(stage <= 5 ? 1 : stage <= 15 ? 2 : stage < 30 ? 3 : 4);
            set.GameCamera();
            return set.Shoot(WIDE, TALL);
        }
    }

    // One sheet of every biome as its first stage looks, and one for each biome that changes from stage to stage.
    private static void Sectors(string label)
    {
        var firsts = new List<Texture2D>();
        foreach (string name in BIOMES)
        {
            BiomeData biome = Biome(name);
            firsts.Add(GameView(biome.looks[0], biome.looks[0].firstStage));
            if (biome.looks.Length > 1) Sector(name, label);
        }
        Save(firsts, 3, "Biomes_" + label);
    }

    /// <summary>The stages of one biome side by side, as the player sees them.</summary>
    public static void Sector(string name, string label)
    {
        var tiles = new List<Texture2D>();
        foreach (BiomeLook look in Biome(name).looks) tiles.Add(GameView(look, look.firstStage));
        Save(tiles, tiles.Count, $"{name}_{label}");
    }

    private static void Save(List<Texture2D> tiles, int columns, string name)
    {
        int rows = (tiles.Count + columns - 1) / columns;
        var sheet = new Texture2D(columns * WIDE, rows * TALL, TextureFormat.RGB24, false);
        for (int i = 0; i < tiles.Count; i++)
        {
            sheet.SetPixels(i % columns * WIDE, (rows - 1 - i / columns) * TALL, WIDE, TALL, tiles[i].GetPixels());
            UnityEngine.Object.DestroyImmediate(tiles[i]);
        }
        File.WriteAllBytes(FOLDER + name + ".png", sheet.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(sheet);
    }
    #endregion

    // Sanctuary
    #region
    /// <summary>
    /// The camp at all four Ranks on the shortest phone, clean and with every touch area outlined. A full roster with one
    /// Specialist Downed and one recovering.
    /// </summary>
    public static void Camp(string label) => Sheet($"Camp_{label}", 4, 2, (column, row) => CampShot(column + 1, Crew(), 960, row == 0, WIDE), WIDE, 960);

    /// <summary>An open building at all four Ranks, on a phone and on a PC. Without the panel beside it.</summary>
    public static void Shop(SanctuaryBuilding building, string label)
    {
        Sheet($"Shop_{building}_{label}_tall", 4, 1, (column, row) => CampShot(column + 1, Crew(), 960, false, WIDE, building), WIDE, 960);
        Sheet($"Shop_{building}_{label}_wide", 2, 2, (column, row) => CampShot((1 - row) * 2 + column + 1, Crew(), 720, false, 1280, building), 1280, 720);
    }

    private static GameData Crew()
    {
        var data = new GameData { specialistRoster = new List<Survivor>() };
        string[] names = { "Omar", "Freya", "Silas", "Hana", "Boone", "Zoya" };
        for (int i = 0; i < names.Length; i++)
        {
            data.specialistRoster.Add(new Survivor { survivorName = names[i], archetypeName = ((SpecialistClass)(i % 3)).ToString(), tier = 1 + i / 2, status = i == 3 ? SurvivorStatus.Downed : i == 5 ? SurvivorStatus.Recovering : SurvivorStatus.Ready });
        }
        return data;
    }

    // With the pipeline of a phone. Row 0 is the lowest one.
    private static void Sheet(string file, int columns, int rows, Func<int, int, Texture2D> shoot, int wide, int tall)
    {
        Directory.CreateDirectory(FOLDER);
        RenderPipelineAsset own = QualitySettings.renderPipeline;
        QualitySettings.renderPipeline = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
        var sheet = new Texture2D(wide * columns, tall * rows, TextureFormat.RGB24, false);
        bool hadFog = RenderSettings.fog;
        FogMode fogMode = RenderSettings.fogMode;
        try
        {
            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    Texture2D shot = shoot(column, row);
                    sheet.SetPixels(column * wide, row * tall, wide, tall, shot.GetPixels());
                    UnityEngine.Object.DestroyImmediate(shot);
                }
            }
        }
        finally
        {
            QualitySettings.renderPipeline = own;
            RenderSettings.fog = hadFog;
            RenderSettings.fogMode = fogMode;
        }
        File.WriteAllBytes($"{FOLDER}{file}.png", sheet.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(sheet);
    }

    private static Texture2D CampShot(int rank, GameData data, int tall, bool isOutlined, int wide = WIDE, SanctuaryBuilding? inside = null)
    {
        var look = new SavedLook();
        Scene scene = EditorSceneManager.NewPreviewScene();
        var target = new RenderTexture(wide, tall, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 };
        try
        {
            var camp = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Resources/Camp/Camp_Rank{rank}.prefab"), scene);
            var view = camp.GetComponent<CampView>();
            view.SetRank(rank);
            view.Crew.Seat(data, name => AssetDatabase.LoadAssetAtPath<SurvivorArchetype>($"Assets/Resources/SurvivorArchetypes/{name}.asset"));
            var eye = new GameObject("Camera");
            SceneManager.MoveGameObjectToScene(eye, scene);
            var camera = eye.AddComponent<Camera>();
            camera.scene = scene;
            camera.enabled = false;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.nearClipPlane = 0.3f;
            camera.targetTexture = target;
            view.Apply(camera);
            if (inside.HasValue) view.Show(inside.Value, camera);
            camera.Render();

            RenderTexture before = RenderTexture.active;
            RenderTexture.active = target;
            var picture = new Texture2D(wide, tall, TextureFormat.RGB24, false);
            picture.ReadPixels(new Rect(0, 0, wide, tall), 0, 0);
            RenderTexture.active = before;
            if (isOutlined)
            {
                Color[] inks = { Color.cyan, Color.yellow, Color.green, Color.white };
                for (int i = 0; i < view.Buildings.Count; i++)
                {
                    Rect area = CampView.ViewRect(camera, view.Buildings[i].bounds);
                    Outline(picture, area, inks[i]);
                    Vector2 marker = camera.WorldToViewportPoint(view.Buildings[i].marker);
                    Outline(picture, new Rect(marker.x - 0.12f, marker.y - 0.015f, 0.24f, 0.03f), inks[i]);
                }
            }
            picture.Apply();
            camera.targetTexture = null;
            return picture;
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
            target.Release();
            UnityEngine.Object.DestroyImmediate(target);
            look.Restore();
        }
    }

    private static void Outline(Texture2D picture, Rect area, Color ink)
    {
        int left = Mathf.Clamp((int)(area.xMin * picture.width), 0, picture.width - 3), right = Mathf.Clamp((int)(area.xMax * picture.width), 0, picture.width - 3);
        int low = Mathf.Clamp((int)(area.yMin * picture.height), 0, picture.height - 3), high = Mathf.Clamp((int)(area.yMax * picture.height), 0, picture.height - 3);
        for (int line = 0; line < 3; line++)
        {
            for (int x = left; x <= right; x++)
            {
                picture.SetPixel(x, low + line, ink);
                picture.SetPixel(x, high + line, ink);
            }
            for (int y = low; y <= high; y++)
            {
                picture.SetPixel(left + line, y, ink);
                picture.SetPixel(right + line, y, ink);
            }
        }
    }
    #endregion

    // Contrast
    #region
    /// <summary>Every figure on every look, with the closest call of each figure at the end.</summary>
    public static void Table(List<Subject> subjects, StringBuilder report)
    {
        var closest = new Dictionary<string, (float difference, string place)>();
        foreach (string name in BIOMES)
        foreach (BiomeLook look in Biome(name).looks)
        {
            using (var set = new Stage(look, look.firstStage))
            {
                set.GameCamera();
                Texture2D without = set.Shoot(WIDE, TALL);
                foreach (Subject subject in subjects)
                {
                    GameObject model = set.Add(subject, new Vector3(-2.5f, 0f, subject.isSquad ? 0f : 14f));
                    Texture2D with = set.Shoot(WIDE, TALL);
                    Texture2D mask = set.Mask(model);
                    UnityEngine.Object.DestroyImmediate(model);
                    (float figure, float road) = Measure(with, without, mask);
                    string place = $"{name} {look.firstStage}";
                    report.AppendLine($"{subject.name} on {place}: L* {figure:0.0}, road {road:0.0}, difference {figure - road:0.0}");
                    if (!closest.TryGetValue(subject.name, out var worst) || Mathf.Abs(figure - road) < Mathf.Abs(worst.difference)) closest[subject.name] = (figure - road, place);
                    UnityEngine.Object.DestroyImmediate(with);
                    UnityEngine.Object.DestroyImmediate(mask);
                }
                UnityEngine.Object.DestroyImmediate(without);
            }
        }
        report.AppendLine("\nClosest to the road:");
        foreach (KeyValuePair<string, (float difference, string place)> worst in closest) report.AppendLine($"{worst.Key}: {worst.Value.difference:0.0} on {worst.Value.place}");
    }

    private static (float, float) Measure(Texture2D with, Texture2D without, Texture2D mask)
    {
        Color[] shape = mask.GetPixels(), figure = with.GetPixels(), road = without.GetPixels();
        int low = TALL, high = 0;
        for (int i = 0; i < shape.Length; i++)
        {
            if (shape[i].r < 0.5f) continue;
            low = Mathf.Min(low, i / WIDE);
            high = Mathf.Max(high, i / WIDE);
        }
        float from = Mathf.Lerp(high, low, UPPER_SHARE), figureSum = 0f, roadSum = 0f;
        int count = 0;
        for (int i = 0; i < shape.Length; i++)
        {
            if (shape[i].r < 0.5f || i / WIDE < from) continue;
            figureSum += Lightness(figure[i]);
            roadSum += Lightness(road[i]);
            count++;
        }
        return count == 0 ? (0f, 0f) : (figureSum / count, roadSum / count);
    }

    private static float Lightness(Color color)
    {
        Color linear = color.linear;
        float y = 0.2126f * linear.r + 0.7152f * linear.g + 0.0722f * linear.b;
        return y > 0.008856f ? 116f * Mathf.Pow(y, 1f / 3f) - 16f : 903.3f * y;
    }

    // Machado 2009, full strength, for linear colors: red-blind, green-blind, blue-blind.
    private static readonly Matrix4x4[] VISIONS =
    {
        Rows(0.152286f, 1.052583f, -0.204868f, 0.114503f, 0.786281f, 0.099216f, -0.003882f, -0.048116f, 1.051998f),
        Rows(0.367322f, 0.860646f, -0.227968f, 0.280085f, 0.672501f, 0.047413f, -0.011820f, 0.042940f, 0.968881f),
        Rows(1.255528f, -0.076749f, -0.178779f, -0.078411f, 0.930809f, 0.147602f, 0.004733f, 0.691367f, 0.303900f)
    };

    private static Matrix4x4 Rows(float a, float b, float c, float d, float e, float f, float g, float h, float i)
    {
        Matrix4x4 matrix = Matrix4x4.identity;
        matrix.SetRow(0, new Vector4(a, b, c, 0f));
        matrix.SetRow(1, new Vector4(d, e, f, 0f));
        matrix.SetRow(2, new Vector4(g, h, i, 0f));
        return matrix;
    }

    private static Texture2D Recolor(Texture2D source, Func<Vector3, Vector3> change)
    {
        Color[] pixels = source.GetPixels();
        for (int i = 0; i < pixels.Length; i++)
        {
            Color linear = pixels[i].linear;
            Vector3 changed = change(new Vector3(linear.r, linear.g, linear.b));
            pixels[i] = new Color(Mathf.Clamp01(changed.x), Mathf.Clamp01(changed.y), Mathf.Clamp01(changed.z)).gamma;
        }
        var result = new Texture2D(source.width, source.height, TextureFormat.RGB24, false);
        result.SetPixels(pixels);
        return result;
    }
    #endregion

    public static BiomeData Biome(string name) => AssetDatabase.LoadAssetAtPath<BiomeData>($"Assets/GameData/Biomes/Biome_{name}.asset");

    // The open scene lends its fog and ambient light, so they are put back afterwards.
    private class SavedLook
    {
        private readonly Color fog = RenderSettings.fogColor, ambient = RenderSettings.ambientLight;
        private readonly float start = RenderSettings.fogStartDistance, end = RenderSettings.fogEndDistance;
        private readonly AmbientMode mode = RenderSettings.ambientMode;

        public void Restore()
        {
            RenderSettings.fogColor = fog;
            RenderSettings.ambientLight = ambient;
            RenderSettings.fogStartDistance = start;
            RenderSettings.fogEndDistance = end;
            RenderSettings.ambientMode = mode;
        }
    }

    /// <summary>A hidden scene with one biome's road, light and fog.</summary>
    public class Stage : IDisposable
    {
        private readonly Scene scene = EditorSceneManager.NewPreviewScene();
        private readonly Camera camera;
        private readonly BiomeLook biome;
        private readonly SavedLook look = new SavedLook();
        private readonly Horde horde; // Each holds five stages.

        public Stage(BiomeLook biome, int stage = 1)
        {
            this.biome = biome;
            horde = (Horde)Mathf.Clamp((stage - 1) / 5, 0, 5);
            RenderSettings.fogColor = biome.fogColor;
            RenderSettings.fogStartDistance = biome.fogStart;
            RenderSettings.fogEndDistance = biome.fogEnd;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = biome.ambientColor;
            Shader.SetGlobalColor("_RimColor", biome.rimColor);
            Shader.SetGlobalFloat("_RoadScrollDist", 0.6f);
            Shader.SetGlobalVector("_SquadPose", new Vector4(1f, 0f, 0f, 0f));

            var sun = Create("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = biome.lightColor;
            sun.intensity = biome.lightIntensity;
            sun.useColorTemperature = true;
            sun.colorTemperature = SUN_KELVIN;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(biome.lightAngles);

            var volume = Create("Volume").AddComponent<Volume>();
            volume.sharedProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Settings/SampleSceneProfile.asset");

            camera = Create("Camera").AddComponent<Camera>();
            camera.scene = scene;
            camera.enabled = false;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = biome.fogColor;
            camera.nearClipPlane = 0.3f;
            camera.farClipPlane = 200f;
            camera.gameObject.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;

            for (int i = 0; i < 4; i++)
            {
                Transform tile = Place("Assets/Prefabs/Road.prefab", new Vector3(0f, 0f, i * 50f)).transform;
                RoadManager.Dress(tile, biome);
            }
            if (biome.roadside.Length == 0) return;
            // The same pieces in the same order as in the game.
            var deck = new RoadsideDeck(biome.roadside.Length, stage);
            for (int i = 0; i < 7; i++)
            {
                RoadsidePiece piece = biome.roadside[deck.Next()];
                GameObject shown = Create("Roadside");
                shown.AddComponent<MeshFilter>().sharedMesh = piece.mesh;
                shown.AddComponent<MeshRenderer>().sharedMaterial = biome.roadsideMaterial;
                shown.transform.SetPositionAndRotation(new Vector3(0f, 0f, -2.5f + i * biome.roadsideLength), Quaternion.Euler(0f, piece.canTurn && deck.FlipCoin() ? 180f : 0f, 0f));
            }
        }

        private GameObject Create(string name)
        {
            var created = new GameObject(name);
            SceneManager.MoveGameObjectToScene(created, scene);
            return created;
        }

        public GameObject Show(string name, Vector3 position, Mesh mesh, Material material)
        {
            GameObject shown = Create(name);
            shown.transform.position = position;
            shown.AddComponent<MeshFilter>().sharedMesh = mesh;
            shown.AddComponent<MeshRenderer>().sharedMaterial = material;
            return shown;
        }

        /// <summary>The hero in pieces, from aiming at 0 to the pistol beside the head at 1.</summary>
        public void Hero(int rank, Vector3 road, float share)
        {
            FigureLibrary.HeroPieces pieces = Library.Hero(rank, PlayerVisuals.IS_LEADER_FEMALE);
            Show("Hero", road + Vector3.up * 0.5f, pieces.standing, CombatArt.Load("Squad"));
            Transform body = Create("Arms").transform;
            body.position = road;
            body.localScale = HeroArms.BUILD;
            HeroArms.Create(body, pieces, Library.heroMaterial).Show(HeroArms.Between(HeroArms.AIMED, HeroArms.RAISED, share));
        }

        /// <summary>The hero sits in the open back of a vehicle and looks at the camera. Returns where.</summary>
        public Vector3 Ride(string vehicle, int rank, int beat = 0)
        {
            var placed = Place($"Assets/Resources/Convoy/{vehicle}.prefab", Vector3.zero).GetComponent<Convoy>();
            MenuHero.Create(placed.Body, placed.Door, rank).Hold(beat);
            return placed.Door;
        }

        public GameObject Place(string prefab, Vector3 position)
        {
            var placed = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(prefab), scene);
            placed.transform.position = position;
            return placed;
        }

        public GameObject Add(Subject subject, Vector3 road)
        {
            GameObject added;
            if (subject.prefab != null) added = Place(subject.prefab, road + Vector3.up * subject.rootY);
            else
            {
                added = Create(subject.name);
                added.transform.position = road + Vector3.up * subject.rootY;
                added.AddComponent<MeshFilter>();
                added.AddComponent<MeshRenderer>().sharedMaterial = CombatArt.Load("Squad");
            }
            var figure = added.GetComponentInChildren<MeshFilter>();
            if (subject.mesh != null) figure.sharedMesh = subject.mesh;
            if (subject.person != null) SpecialistLooks.Instance.Dress(figure.GetComponent<MeshRenderer>(), new Survivor { survivorName = subject.person }, subject.kind, subject.tier);
            return added;
        }

        /// <summary>A boss in one stance. With a progress from 0 to 1 its strike is on the way, drawn as LaneStrike does.</summary>
        /// <summary>One about to land, and two that burn.</summary>
        public void Hazards(string prefab)
        {
            for (int i = 0; i < 3; i++)
            {
                Transform hazard = Place($"Assets/Prefabs/{prefab}.prefab", new Vector3(i % 2 == 0 ? -2.5f : 2.5f, 0f, 6f + i * 7f)).transform;
                hazard.Find("Marker").gameObject.SetActive(i == 0);
                hazard.Find("Marker/Closing").localScale = new Vector3(0.6f, 1f, 0.6f);
                hazard.Find("Pool").gameObject.SetActive(i > 0);
                hazard.Find("Canister").gameObject.SetActive(i == 0);
                hazard.Find("Canister").localPosition = new Vector3(0f, 4.5f, 5f);
            }
        }

        public GameObject Boss(string prefab, Vector3 root, BossStance stance, FlashState state, float progress)
        {
            GameObject boss = Place($"Assets/Prefabs/{prefab}.prefab", root);
            boss.GetComponent<BossPose>().Show(stance);
            boss.GetComponent<HitFlash>().SetRest(state);
            var partner = boss.GetComponentInChildren<BossPartner>();
            if (partner != null)
            {
                partner.transform.localPosition = new Vector3(root.x > 0f ? -5f : 5f, 0f, 0f);
                partner.GetComponent<BossPose>().Show(stance == BossStance.Open ? stance : BossStance.Walk);
                if (stance == BossStance.Open) partner.HitFlash.SetRest(state);
            }
            if (progress < 0f) return boss;
            const float LENGTH = 32f, NEAR = -5f;
            Transform strike = boss.GetComponentInChildren<LaneStrike>(true).transform, warning = strike.Find("Warning"), fill = strike.Find("Fill");
            strike.gameObject.SetActive(true);
            warning.position = new Vector3(root.x, 0.05f, NEAR + LENGTH * 0.5f);
            warning.localScale = new Vector3(4.5f, 0.02f, LENGTH);
            fill.position = new Vector3(root.x, 0.08f, NEAR + LENGTH - LENGTH * progress * 0.5f);
            fill.localScale = new Vector3(4.5f, 0.02f, LENGTH * progress);
            return boss;
        }

        /// <summary>A gate before anyone paid attention to it, worn down by some stages or locks, or locked.</summary>
        public GameObject Gate(string prefab, Vector3 road, int worn = 0, bool isLocked = false)
        {
            GameObject gate = Place($"Assets/Prefabs/{prefab}.prefab", road);
            Transform visual = gate.transform.Find("Visual"), shutter = gate.transform.Find("Shutter");
            foreach (Transform child in gate.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == "Paid" || child.name == "Glow" || isLocked && (child.name == "Reward" || child.name == "Chevrons")) child.gameObject.SetActive(false);
                if (child.parent == visual && visual != null && child.name is "Intact" or "Damaged" or "Wrecked") child.gameObject.SetActive(child.name == (worn == 0 ? "Intact" : worn == 1 ? "Damaged" : "Wrecked"));
            }
            var doors = gate.GetComponentInChildren<VaultDoors>(true);
            if (doors != null) doors.Pose(worn);
            shutter.gameObject.SetActive(isLocked);
            if (!isLocked) return gate;
            gate.GetComponent<HitFlash>().SetRest(FlashState.GateLocked);
            gate.GetComponent<Gate>().ShowLocked(true);
            return gate;
        }

        public void Wreck(Vector3 road, float passed) => Place("Assets/Prefabs/VaultWreck.prefab", road).GetComponent<VaultWreck>().Preview(road, passed);

        // In the formation of PlayerVisuals and SpecialistSquad.
        public void Crowd(int rank)
        {
            Squad(rank, 3, 10, new Vector3(-2.5f, 0f, 0f));
            Vector2[] zombies = { new Vector2(-2.9f, 10f), new Vector2(-1.8f, 13f), new Vector2(2.4f, 12f), new Vector2(2f, 17f), new Vector2(3.1f, 20f), new Vector2(-2.4f, 24f), new Vector2(2.6f, 28f), new Vector2(-2.7f, 35f), new Vector2(2.3f, 45f) };
            for (int i = 0; i < zombies.Length; i++)
            {
                Subject zombie = i == 2 ? Runner(0, horde) : i == 5 ? Heavy(horde) : i == 6 ? Spitter(horde) : i == 7 ? Runner(1, horde) : Shambler(i * 3 % ZombieArt.SHAMBLERS, horde);
                Add(zombie, new Vector3(zombies[i].x, 0f, zombies[i].y));
            }
        }

        public void Squad(int rank, int specialists, int riflemen, Vector3 center)
        {
            Add(Leader(rank), center + SquadFormation.LEADER);
            for (int i = 0; i < specialists; i++)
            {
                SquadFormation.Spot spot = SquadFormation.Specialist(i, specialists);
                Add(Specialist((SpecialistClass)i, Mathf.Min(rank, 3), i % 2 == 0), center + spot.position).transform.rotation = Quaternion.Euler(0f, spot.yaw, 0f);
            }
            for (int i = 0; i < riflemen; i++)
            {
                SquadFormation.Spot spot = SquadFormation.Rifleman(i, 5, 0.9f, 0.9f, specialists > 0 ? 1.5f : 0f);
                Subject rifleman = Rifleman(rank, 0);
                rifleman.mesh = Library.Rifleman(rank, i / 5, SquadFormation.Column(i, 5));
                Add(rifleman, center + spot.position).transform.rotation = Quaternion.Euler(0f, spot.yaw, 0f);
            }
        }

        public void Look(Vector3 from, Vector3 at, float fieldOfView)
        {
            camera.fieldOfView = fieldOfView;
            camera.transform.position = from;
            camera.transform.LookAt(at);
        }

        // As CameraFollow sets it up for a small squad.
        public void GameCamera()
        {
            camera.fieldOfView = 60f;
            camera.transform.SetPositionAndRotation(new Vector3(0f, 15f, -11.2f), Quaternion.Euler(32f, 0f, 0f));
        }

        public Texture2D Shoot(int width, int height)
        {
            var target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            target.antiAliasing = ((UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline).msaaSampleCount;
            camera.targetTexture = target;
            camera.Render();
            RenderTexture before = RenderTexture.active;
            RenderTexture.active = target;
            var picture = new Texture2D(width, height, TextureFormat.RGB24, false);
            picture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            picture.Apply();
            RenderTexture.active = before;
            camera.targetTexture = null;
            target.Release();
            UnityEngine.Object.DestroyImmediate(target);
            return picture;
        }

        // Plain black on a pale ground.
        public Texture2D Silhouette(GameObject model) => Silhouette(new List<GameObject> { model }, WIDE, TALL);

        public Texture2D Silhouette(List<GameObject> models, int width, int height) => Flat(models, Color.black, new Color(0.7f, 0.7f, 0.7f), width, height);

        public Texture2D Mask(GameObject model) => Flat(new List<GameObject> { model }, Color.white, Color.black, WIDE, TALL);

        private Texture2D Flat(List<GameObject> models, Color figure, Color ground, int width, int height)
        {
            var material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            material.SetColor("_BaseColor", figure);
            var hidden = new List<Renderer>();
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (models.Contains(root)) continue;
                foreach (Renderer other in root.GetComponentsInChildren<Renderer>())
                {
                    if (!other.enabled) continue;
                    other.enabled = false;
                    hidden.Add(other);
                }
            }
            var own = new Dictionary<Renderer, Material[]>();
            foreach (GameObject model in models)
            foreach (Renderer part in model.GetComponentsInChildren<Renderer>())
            {
                own[part] = part.sharedMaterials;
                part.sharedMaterials = Array.ConvertAll(part.sharedMaterials, _ => material);
            }
            bool hadFog = RenderSettings.fog;
            RenderSettings.fog = false;
            var data = camera.GetComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = false;
            camera.backgroundColor = ground;

            Texture2D picture = Shoot(width, height);

            camera.backgroundColor = biome.fogColor;
            data.renderPostProcessing = true;
            RenderSettings.fog = hadFog;
            foreach (KeyValuePair<Renderer, Material[]> part in own) part.Key.sharedMaterials = part.Value;
            foreach (Renderer other in hidden) other.enabled = true;
            UnityEngine.Object.DestroyImmediate(material);
            return picture;
        }

        public void Dispose()
        {
            EditorSceneManager.ClosePreviewScene(scene);
            look.Restore();
        }
    }
}
