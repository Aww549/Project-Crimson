using System.Text;
using UnityEditor;
using UnityEngine;
using static SectorArt;
using static SceneryKit;

/// <summary>
/// The Quarantine Zone. Stages 16 to 20 follow three lost medicine convoys down Checkpoint Row, into the Siren's storm.
/// Stages 21 to 25 cross the Wards, which dead guards still hold. Stages 26 to 30 lead to where it began, and end in a white dawn.
/// Nothing here is magenta, pure red or shaped like a standing person, because those mean danger.
/// </summary>
public static class QuarantineArt
{
    private static readonly Color MUD = new Color(0.31f, 0.28f, 0.24f), WET = new Color(0.25f, 0.28f, 0.3f), GRAVEL = new Color(0.4f, 0.39f, 0.36f), PALE = new Color(0.47f, 0.47f, 0.46f), WALL = new Color(0.43f, 0.44f, 0.44f);
    private static readonly Color MEADOW = new Color(0.33f, 0.36f, 0.24f), BOARD = new Color(0.5f, 0.42f, 0.22f), ASH = new Color(0.52f, 0.515f, 0.5f), BLACKTOP = new Color(0.29f, 0.3f, 0.32f);
    private static readonly Color[] FRONTS = { new Color(0.42f, 0.31f, 0.27f), new Color(0.43f, 0.42f, 0.38f), new Color(0.32f, 0.37f, 0.39f), new Color(0.45f, 0.39f, 0.3f) };

    [MenuItem("The Last Mile/Art/Generate Quarantine")]
    private static void Menu() => Debug.Log(Generate());

    /// <summary>All fifteen stages, or only one of them.</summary>
    public static string Generate(int onlyStage = 0)
    {
        var log = new StringBuilder();
        string[] biomes = { "Biome_CheckpointRow", "Biome_Wards", "Biome_GroundZero" };
        for (int i = 0; i < biomes.Length; i++)
        {
            int first = 16 + i * 5, last = first + 4;
            if (onlyStage != 0 && (onlyStage < first || onlyStage > last)) continue;
            var sector = new Sector { name = "Quarantine", biome = biomes[i], first = first, last = last, light = Light, ground = Ground, divider = Divider, build = Build, canTurn = (stage, piece) => false, roadside = Roadside };
            SectorArt.Generate(sector, log, onlyStage).endlessStage = first;
        }
        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    private static Material Roadside(int stage)
    {
        switch (stage)
        {
            case 20: case 24: case 25: case 28: return Scenery("Roadside_Cold", new Color(0.95f, 1.25f, 1.4f));
            case 29: return Scenery("Roadside_Lamps", new Color(1.45f, 0.92f, 0.38f));
            default: return Plain();
        }
    }

    // As in the other sectors, the sun stands behind the squad, and night stays in the sky and the fog.
    private static BiomeLook Light(int stage)
    {
        switch (stage)
        {
            case 16: // Flat and pale. No sun, only light.
                return Look(new Color(0.94f, 0.96f, 1f), 1.7f, new Vector3(58f, 335f, 0f), new Color(0.52f, 0.54f, 0.57f), new Color(0.6f, 0.62f, 0.63f), new Color(0.42f, 0.44f, 0.46f));
            case 17: // A sour haze.
                return Look(new Color(1f, 0.97f, 0.84f), 1.8f, new Vector3(48f, 332f, 0f), new Color(0.5f, 0.52f, 0.48f), new Color(0.57f, 0.56f, 0.43f), new Color(0.5f, 0.48f, 0.3f));
            case 18: // Rain light.
                return Look(new Color(0.8f, 0.9f, 1f), 1.6f, new Vector3(55f, 336f, 0f), new Color(0.46f, 0.51f, 0.56f), new Color(0.38f, 0.44f, 0.48f), new Color(0.42f, 0.48f, 0.54f));
            case 19: // Dusk under a storm.
                return Look(new Color(0.84f, 0.86f, 1f), 1.8f, new Vector3(42f, 340f, 0f), new Color(0.44f, 0.46f, 0.57f), new Color(0.24f, 0.27f, 0.36f), new Color(0.42f, 0.42f, 0.55f));
            case 20: // The storm itself. Black and green, so the magenta scream has the sky to itself.
                return Look(new Color(0.84f, 0.96f, 0.94f), 1.7f, new Vector3(46f, 338f, 0f), new Color(0.4f, 0.45f, 0.46f), new Color(0.06f, 0.1f, 0.095f), new Color(0.38f, 0.5f, 0.48f));
            case 21: // Washed clean.
                return Look(new Color(1f, 0.94f, 0.82f), 2.3f, new Vector3(36f, 334f, 0f), new Color(0.44f, 0.51f, 0.61f), new Color(0.55f, 0.7f, 0.8f), new Color(0.52f, 0.5f, 0.44f));
            case 22: // Hard noon.
                return Look(new Color(1f, 0.98f, 0.92f), 2.6f, new Vector3(66f, 334f, 0f), new Color(0.4f, 0.42f, 0.46f), new Color(0.74f, 0.73f, 0.67f), new Color(0.5f, 0.5f, 0.46f));
            case 23: // Low and cold, with long shadows.
                return Look(new Color(1f, 0.92f, 0.8f), 2.1f, new Vector3(28f, 342f, 0f), new Color(0.44f, 0.5f, 0.64f), new Color(0.62f, 0.59f, 0.57f), new Color(0.65f, 0.5f, 0.34f));
            case 24: // Blue hour.
                return Look(new Color(0.76f, 0.86f, 1f), 1.7f, new Vector3(40f, 338f, 0f), new Color(0.42f, 0.48f, 0.6f), new Color(0.15f, 0.25f, 0.39f), new Color(0.38f, 0.48f, 0.6f));
            case 25: // Searchlights. The road is a neutral gray, for a yellow guard, a blue shield and a red lane.
                return Look(new Color(0.94f, 0.97f, 1f), 1.9f, new Vector3(50f, 334f, 0f), new Color(0.39f, 0.42f, 0.48f), new Color(0.05f, 0.065f, 0.09f), new Color(0.46f, 0.5f, 0.54f));
            case 26: // Years of quiet.
                return Look(new Color(1f, 0.95f, 0.8f), 2.1f, new Vector3(38f, 334f, 0f), new Color(0.46f, 0.51f, 0.51f), new Color(0.62f, 0.65f, 0.54f), new Color(0.55f, 0.52f, 0.34f));
            case 27: // Mauve dusk.
                return Look(new Color(1f, 0.83f, 0.8f), 1.8f, new Vector3(30f, 343f, 0f), new Color(0.46f, 0.47f, 0.57f), new Color(0.39f, 0.34f, 0.43f), new Color(0.58f, 0.44f, 0.5f));
            case 28: // Charcoal, and somebody left the lights on.
                return Look(new Color(0.9f, 0.95f, 1f), 1.7f, new Vector3(46f, 337f, 0f), new Color(0.41f, 0.43f, 0.48f), new Color(0.085f, 0.09f, 0.11f), new Color(0.42f, 0.45f, 0.5f));
            case 29: // Deep indigo.
                return Look(new Color(0.8f, 0.82f, 1f), 1.7f, new Vector3(44f, 336f, 0f), new Color(0.41f, 0.41f, 0.56f), new Color(0.075f, 0.065f, 0.18f), new Color(0.42f, 0.38f, 0.56f));
            default: // White dawn. The road stays gray.
                return Look(new Color(1f, 0.97f, 0.94f), 1.9f, new Vector3(34f, 341f, 0f), new Color(0.49f, 0.5f, 0.53f), new Color(0.8f, 0.79f, 0.77f), new Color(0.55f, 0.54f, 0.52f));
        }
    }

    // Road
    #region
    private static MeshKit Ground(int stage)
    {
        var kit = new MeshKit(50 + stage) { Wear = 0f };
        switch (stage)
        {
            case 16:
                Lanes(kit, ASPHALT * 0.92f, 0.97f, 1.05f, 24, 0.17f);
                for (int i = 0; i < 12; i++) Crack(kit, ASPHALT * 0.55f);
                for (int i = 0; i < 2; i++) for (int part = 0; part < 14; part++) if (kit.Range(0f, 1f) > 0.3f) kit.Paint(kit.Vary(CREAM * 0.85f, 0.1f)).Panel(new Vector3(-4.55f + part * 0.7f, 0.006f, -2.5f + i * 5f), Vector3.up, 0.6f, 0.07f);
                break;
            case 17: // Whatever they spat here, it ate into the surface.
                Lanes(kit, new Color(0.3f, 0.3f, 0.29f), 0.97f, 1.04f, 24, 0.1f);
                Stains(kit, 13, 0.35f, 1f, new Color(0.375f, 0.375f, 0.315f));
                Stains(kit, 7, 0.15f, 0.4f, new Color(0.23f, 0.23f, 0.2f));
                break;
            case 18: // Thousands of feet, all in one direction.
                Lanes(kit, new Color(0.29f, 0.28f, 0.265f), 0.88f, 1.05f, 32, 0.05f);
                for (int i = 0; i < 34; i++) Drag(kit, MUD * kit.Range(0.68f, 0.85f));
                Stains(kit, 7, 0.4f, 0.9f, WET);
                break;
            case 19:
                Lanes(kit, new Color(0.29f, 0.3f, 0.325f), 0.95f, 1.04f, 24, 0.12f);
                for (int i = 0; i < 14; i++) Drag(kit, new Color(0.235f, 0.24f, 0.26f));
                for (int i = 0; i < 30; i++) Flat(kit, kit.Range(-4.8f, 4.8f), kit.Range(-4.8f, 4.8f), kit.Range(0.08f, 0.17f), kit.Vary(PAPER * 0.72f, 0.15f));
                for (int i = 0; i < 8; i++) Crack(kit, ASPHALT * 0.55f);
                break;
            case 20:
                Slabs(kit, new Color(0.31f, 0.33f, 0.335f), 0.6f, 0.1f);
                Stains(kit, 14, 0.5f, 1.2f, new Color(0.25f, 0.28f, 0.29f));
                break;
            case 21:
                Lanes(kit, ASPHALT * 0.98f, 1.04f, 0.98f, 24, 0.06f);
                Stains(kit, 9, 0.4f, 1f, new Color(0.29f, 0.35f, 0.41f)); // The sky, in what the storm left.
                break;
            case 22:
                Lanes(kit, new Color(0.265f, 0.258f, 0.242f), 0.9f, 1.04f, 32, 0f); // Dark, because the noon sun is hard and a Shambler is pale.
                for (int i = 0; i < 60; i++) Flat(kit, kit.Range(-4.8f, 4.8f), kit.Range(-4.9f, 4.9f), kit.Range(0.05f, 0.13f), kit.Vary(GRAVEL * (i % 3 == 0 ? 0.7f : 1.05f), 0.1f));
                for (int side = -1; side <= 1; side += 2) for (int i = 0; i < 24; i++) for (int plank = 0; plank < 3; plank++) if (kit.Range(0f, 1f) > 0.12f) kit.Paint(kit.Vary(new Color(0.34f, 0.31f, 0.27f), 0.1f)).Panel(new Vector3(side * (4.2f + plank * 0.27f), 0.008f, i * 0.416f - 4.79f), Vector3.up, 0.24f, 0.4f); // Duckboards.
                break;
            case 23:
                Slabs(kit, new Color(0.35f, 0.365f, 0.39f), 0.6f, 0.13f);
                for (int i = 0; i < 9; i++) Crack(kit, CONCRETE * 0.5f);
                break;
            case 24:
                Lanes(kit, new Color(0.3f, 0.32f, 0.35f), 0.97f, 1.04f, 24, 0.1f);
                Plates(kit, 6, new Color(0.35f, 0.365f, 0.385f));
                for (int i = 0; i < 10; i++) for (int side = -1; side <= 1; side += 2) kit.Paint(kit.Vary(BOARD, 0.1f)).Panel(new Vector3(side * 4.65f, 0.006f, i - 4.5f), Vector3.up, 0.6f, 0.035f);
                break;
            case 25:
                Slabs(kit, new Color(0.345f, 0.35f, 0.36f), 0.62f, 0.05f);
                Stains(kit, 6, 0.4f, 0.9f, new Color(0.3f, 0.305f, 0.32f));
                break;
            case 26: // The road is slowly giving up.
                Lanes(kit, new Color(0.31f, 0.31f, 0.29f), 0.98f, 1.03f, 24, 0.12f);
                Stains(kit, 10, 0.2f, 0.6f, new Color(0.27f, 0.3f, 0.2f));
                for (int i = 0; i < 14; i++) Crack(kit, i % 3 == 0 ? ASPHALT * 0.5f : new Color(0.25f, 0.3f, 0.17f));
                break;
            case 27:
                Slabs(kit, new Color(0.35f, 0.355f, 0.38f), 0.7f, 0.16f);
                for (int i = 0; i < 7; i++) Crack(kit, PALE * 0.5f);
                break;
            case 28:
                Slabs(kit, new Color(0.315f, 0.325f, 0.34f), 0.66f, 0.22f);
                Stains(kit, 6, 0.4f, 0.9f, new Color(0.265f, 0.275f, 0.29f));
                break;
            case 29:
                Lanes(kit, new Color(0.3f, 0.305f, 0.345f), 1.03f, 0.99f, 24, 0.02f);
                break;
            default:
                Slabs(kit, new Color(0.345f, 0.345f, 0.35f), 0.74f, 0.08f);
                for (int i = 0; i < 20; i++) Crack(kit, new Color(0.2f, 0.2f, 0.21f));
                Stains(kit, 9, 0.3f, 0.8f, new Color(0.395f, 0.395f, 0.39f)); // Ash.
                break;
        }
        return kit;
    }

    // Where something heavy or many feet went up the road. Z is squeezed, because the tile is stretched.
    private static void Drag(MeshKit kit, Color color)
    {
        float x = kit.Range(-4.4f, 4.4f), z = kit.Range(-4.9f, 3.4f), length = kit.Range(0.5f, 1.5f), wide = kit.Range(0.05f, 0.13f), drift = kit.Range(-0.2f, 0.2f);
        kit.Paint(color).Patch(Vector3.up, new Vector3(x - wide, 0.007f, z), new Vector3(x + drift - wide * 0.5f, 0.007f, z + length), new Vector3(x + drift + wide * 0.5f, 0.007f, z + length), new Vector3(x + wide, 0.007f, z));
    }

    // Always there, because it shows where one lane ends.
    private static MeshKit Divider(int stage)
    {
        var kit = new MeshKit(80 + stage) { Wear = 0f };
        Color white = new Color(0.56f, 0.55f, 0.52f), yellow = new Color(0.53f, 0.43f, 0.2f);
        switch (stage)
        {
            case 16: Dashes(kit, yellow, 0.12f, true); break;
            case 18: Dashes(kit, white * 0.9f, 0.24f); break;
            case 19: Dashes(kit, white * 0.95f, 0.22f); break;
            case 20: Line(kit, white * 0.95f, 0.1f, 0.06f); break;
            case 22: // Whitewashed boards, laid down by hand.
                for (float z = -TILE * 0.5f; z < TILE * 0.5f; z += 2.5f) kit.Paint(kit.Vary(white, 0.08f)).Slab(kit.Range(-0.03f, 0.03f), 0.01f, z + 1.25f, 0.24f, 0.09f, 2.25f);
                break;
            case 23: Dashes(kit, yellow * 1.05f, 0.06f, true); break;
            case 24: Line(kit, yellow * 1.05f, 0.11f, 0.08f); break;
            case 25: Line(kit, white * 1.05f, 0.16f, 0.1f); break;
            case 26:
                for (int i = 0; i < 50; i++)
                {
                    float z = i - TILE * 0.5f, a = Moss(i), b = Moss(i + 1);
                    for (int side = -1; side <= 1; side += 2) kit.Paint(kit.Vary(IVY * 1.25f, 0.14f)).Patch(Vector3.up, new Vector3(0f, 0.03f, z), new Vector3(0f, 0.03f, z + 1f), new Vector3(side * b, -0.02f, z + 1f), new Vector3(side * a, -0.02f, z));
                    if (i % 2 == 0) Tuft(kit, new Vector3(kit.Range(-0.12f, 0.12f), 0.01f, z + 0.5f), 0.16f, IVY * 1.5f, 3);
                }
                break;
            case 27: Line(kit, new Color(0.3f, 0.42f, 0.47f), 0.12f, 0.12f); break; // Follow the blue line to Ward 1.
            case 28:
                kit.Paint(new Color(0.2f, 0.21f, 0.23f)).Panel(new Vector3(0f, -0.005f, 0f), Vector3.up, 0.34f, TILE);
                for (float z = -TILE * 0.5f; z < TILE * 0.5f; z += 2.5f) kit.Paint(kit.Vary(new Color(0.52f, 0.54f, 0.56f), 0.05f)).Panel(new Vector3(0f, 0f, z + 1.25f), Vector3.up, 0.2f, 2.42f);
                break;
            case 30: Line(kit, new Color(0.6f, 0.6f, 0.59f), 0.13f, 0.14f); break;
            default: Dashes(kit, white, stage == 29 ? 0f : stage == 21 ? 0.05f : 0.16f); break;
        }
        return kit;
    }

    private static float Moss(int step) => step % 50 == 0 ? 0.28f : 0.28f + Mathf.Sin(step * 2.4f) * 0.09f;

    // One unbroken line, worn away in places.
    private static void Line(MeshKit kit, Color paint, float wide, float worn)
    {
        for (float z = -TILE * 0.5f; z < TILE * 0.5f - 0.01f; z += 1f)
        {
            if (kit.Range(0f, 1f) < worn) continue;
            kit.Paint(kit.Vary(paint, 0.07f)).Panel(new Vector3(0f, 0f, z + 0.5f), Vector3.up, wide * 2f, 1f);
        }
    }
    #endregion

    // Roadside
    #region
    private static void Build(MeshKit kit, int stage, int side, int lot)
    {
        switch (stage)
        {
            case 16: OuterCordon(kit, side, lot); break;
            case 17: FirstConvoy(kit, side, lot); break;
            case 18: SecondConvoy(kit, side, lot); break;
            case 19: TheRow(kit, side, lot); break;
            case 20: EndOfTheRow(kit, side, lot); break;
            case 21: HospitalRoad(kit, side, lot); break;
            case 22: GuardCamp(kit, side, lot); break;
            case 23: LastOrder(kit, side, lot); break;
            case 24: SupplyYard(kit, side, lot); break;
            case 25: LastGate(kit, side, lot); break;
            case 26: PastTheLine(kit, side, lot); break;
            case 27: WardOne(kit, side, lot); break;
            case 28: TheBuilding(kit, side, lot); break;
            case 29: LongNight(kit, side, lot); break;
            default: GroundZero(kit, side, lot); break;
        }
    }

    private static void Land(MeshKit kit, int side, float ground, Color a, Color b, float rough, bool hasSidewalk = false)
    {
        float first = hasSidewalk ? 7.2f : 6.4f, second = hasSidewalk ? 7.4f : 9f;
        Terrain(kit, side, new[] { 4.88f, first, second, 14f, 22f, 34f, 50f }, new[] { 0.012f, hasSidewalk ? 0.05f : 0.01f, ground, ground, ground, -0.1f, -0.3f },
            new[] { a, b, a, b, a * 0.92f, b * 0.8f }, new[] { b, a, b * 0.92f, a, b * 0.85f, a * 0.75f }, rough);
    }

    // Grass that was walked on and never got up again.
    private static void FlatGrass(MeshKit kit, int side, float near, float far, int count, Color color)
    {
        kit.At(Vector3.zero);
        for (int i = 0; i < count; i++)
        {
            Vector3 at = new Vector3(side * kit.Range(near, far), 0.03f, kit.Range(-12f, 11f));
            float wide = kit.Range(0.05f, 0.09f), length = kit.Range(0.8f, 1.5f);
            kit.Paint(kit.Vary(color, 0.18f)).Patch(Vector3.up, at + Vector3.left * wide, at + Vector3.right * wide, at + new Vector3(kit.Range(-0.15f, 0.15f), 0.1f, length));
        }
    }

    // Stage 16: the first line they drew around the city. Everybody in the queue got out and walked.
    private static void OuterCordon(MeshKit kit, int side, int lot)
    {
        Land(kit, side, 0f, GRAVEL * 0.95f, MEADOW, 0.6f);
        Tufts(kit, side, 5.5f, 8f, 0f, 7, 0.4f, DRY);
        switch (lot)
        {
            case 0: // The checkpoint.
                Stand(kit, side, 10f, 0f, 1f); Booth(kit, PALE, 0f, true);
                kit.Paint(FADED_RED).Slab(new Vector3(4.4f, 2.4f, 1.3f), new Vector3(0.18f, 4.4f, 0.18f), new Vector3(0f, 0f, 24f));
                Stand(kit, side, 7.6f, 0f, -6f); Sandbags(kit, 5f, 4);
                Board(kit, side, 11f, 8.6f, "STOP", 3.4f, 1.6f, 2f, BOARD, DARK, 1f);
                Stand(kit, side, 18f, 0f, -2f); Tent(kit, 5f, 7f, CANVAS, true);
                break;
            case 1:
            case 5: // Doors open, keys still in.
                for (int i = 0; i < 4; i++)
                {
                    Along(kit, side, 8.2f + i % 2 * 0.3f, 0f, -9f + i * 5.8f, kit.Range(-5f, 5f)); Car(kit, CARS[(i + lot) % CARS.Length], 0, i == 2);
                    kit.Paint(CARS[(i + lot) % CARS.Length] * 0.9f).Slab(new Vector3(side * 1.35f, 0.75f, 0.35f), new Vector3(0.08f, 0.65f, 1f), new Vector3(0f, side * -55f, 0f));
                }
                for (int i = 0; i < 2; i++) Suitcase(kit.At(Vector3.zero), new Vector3(side * kit.Range(10.5f, 12f), 0f, -5f + i * 7f), CARS[i], kit.Range(0f, 180f), i == 1);
                Trees(kit, side, 14f, 28f, 0f, 4, MEADOW, 0.6f);
                break;
            case 2:
                Board(kit, side, 12.4f, 2f, "QUARANTINE", 10.6f, 2.2f, 3.2f, BOARD, DARK, 1.2f);
                for (int i = 0; i < 3; i++) CrowdBarrier(kit, new Vector3(side * 7f, 0f, -8f + i * 2.6f), 90f + kit.Range(-8f, 8f), i == 1 ? 80f : 0f);
                Trees(kit, side, 16f, 30f, 0f, 4, MEADOW, 0.5f);
                break;
            case 3: // They turned out the first ones here.
                for (int i = 0; i < 2; i++) { Stand(kit, side, 12.5f, 0f, -5.5f + i * 10f, kit.Range(-5f, 5f)); Tent(kit, 5.4f, 7f, i == 0 ? LINEN * 0.9f : CANVAS, i == 0, i * 0.5f); }
                for (int i = 0; i < 4; i++) CrowdBarrier(kit.At(Vector3.zero), new Vector3(side * 7f, 0f, -9f + i * 5f), 90f + kit.Range(-9f, 9f), i == 2 ? -78f : 0f);
                break;
            case 4:
                for (int i = 0; i < 6; i++) RoadsideArt.AddBarrier(kit.At(Vector3.zero), new Vector3(side * 6.6f, 0f, -9.5f + i * 3.6f), kit.Range(-7f, 7f) + (side > 0 ? 0f : 180f), i % 3 == 0);
                Stand(kit, side, 13f, 0f, -2f); Watchtower(kit, 5f, CANVAS, 0f);
                Stand(kit, side, 17f, 0f, 7f, 30f); Trailer(kit, CANVAS, 7f, false);
                break;
            case 6:
                Along(kit, side, 9.6f, 0f, 4f, 172f); Ambulance(kit, true);
                Bed(kit.At(Vector3.zero), new Vector3(side * 8.4f, 0f, 9.4f), 24f);
                Board(kit, side, 9.4f, -7f, "NO ENTRY", 6.5f, 1.5f, 1.8f, LINEN, SPRAY, 0.9f);
                Trees(kit, side, 14f, 28f, 0f, 4, MEADOW, 0.6f);
                break;
            default:
                Stand(kit, side, 16f, 0f, 1f); Block(kit, 14f, 3.4f, 7f, PALE, GRAVEL * 0.8f);
                for (int i = 0; i < 4; i++) Window(kit, new Vector3(-5f + i * 3f, 1.7f, 3.5f), Vector3.forward, 1.9f, 1.2f, i % 2 + 1);
                Door(kit, new Vector3(5.8f, 0f, 3.5f), Vector3.forward, TEAL, 1, true);
                Stand(kit, side, 8f, 0f, 6f, 10f); Sandbags(kit, 4f, 3);
                Trees(kit, side, 23f, 32f, 0f, 2, MEADOW, 0.6f);
                break;
        }
    }

    // Stage 17: five trucks, all open, nothing in them. The paint tells who was here.
    private static void FirstConvoy(MeshKit kit, int side, int lot)
    {
        Color earth = new Color(0.37f, 0.36f, 0.31f), burnt = new Color(0.31f, 0.32f, 0.27f), spit = new Color(0.43f, 0.45f, 0.29f);
        Land(kit, side, 0f, earth, burnt, 0.7f);
        kit.At(Vector3.zero);
        for (int i = 0; i < 3; i++)
        {
            var at = new Vector3(side * kit.Range(6.4f, 11f), 0.05f + i * 0.006f, kit.Range(-10f, 10f));
            float radius = kit.Range(0.7f, 1.6f);
            kit.Paint(burnt * 0.7f).Spot(at, radius * 1.25f).Paint(spit).Spot(at + Vector3.up * 0.02f, radius * 0.8f);
        }
        Tufts(kit, side, 5.5f, 9f, 0f, 6, 0.35f, DRY * 0.85f);
        switch (lot)
        {
            case 0:
            case 4:
                Along(kit, side, 10f, 0f, 2f, lot == 0 ? 14f : 196f); ConvoyTruck(kit, 1, true);
                Spill(kit, side, 7f, 9.6f, lot == 0 ? -7f : 8f, 5);
                Trees(kit, side, 15f, 28f, 0f, 4, burnt, 0.9f);
                break;
            case 1: // On its side.
                kit.At(new Vector3(side * 11.5f, 1.2f, -1f), new Vector3(0f, side * 32f, side * 86f)); ConvoyTruck(kit, 1, true);
                Spill(kit, side, 7f, 12f, -7f, 6);
                Stand(kit, side, 19f, 0f, 4f); House(kit, 9f, 6.5f, WALLS[2] * 0.9f, ROOFS[1], 2, true);
                break;
            case 2:
                Stand(kit, side, 13f, 0f, -3f, 10f); Tent(kit, 5.6f, 8f, spit, true, 0.75f);
                Stand(kit, side, 12f, 0f, 6.5f, -14f); Tent(kit, 4.6f, 6f, CANVAS, false, 0.3f);
                break;
            case 3:
                Along(kit, side, 9.4f, 0f, -4.6f, -6f); ConvoyTruck(kit, 1);
                Along(kit, side, 10.4f, 0f, 5.4f, 18f); ConvoyTruck(kit, 1, true);
                Trees(kit, side, 16f, 28f, 0f, 3, burnt, 0.9f);
                break;
            case 5:
                Board(kit, side, 10.4f, 3f, "CONVOY 1", 6.9f, 1.7f, 2.4f, TEAL, LINEN, 0.95f);
                Spill(kit, side, 7f, 11f, -4f, 7);
                Trees(kit, side, 14f, 28f, 0f, 5, burnt, 0.85f);
                break;
            case 6:
                Stand(kit, side, 17f, 0f, 0f); Block(kit, 15f, 3.6f, 7f, WALLS[0], WALLS[2] * 0.8f);
                for (int i = 0; i < 4; i++) Window(kit, new Vector3(-5.4f + i * 3.4f, 1.7f, 3.5f), Vector3.forward, 2f, 1.3f, i % 2 + 1);
                for (int i = 0; i < 3; i++) kit.Paint(spit * 1.05f).Panel(new Vector3(-4f + i * 4f, 1.5f, 3.62f), Vector3.forward, 0.9f, 2.3f, 6f).Paint(burnt * 0.7f).Panel(new Vector3(-3.4f + i * 4f, 1.2f, 3.61f), Vector3.forward, 1f, 1.9f);
                Stand(kit, side, 9f, 0f, -7f, 60f); Car(kit, CARS[1], 2);
                break;
            default:
                for (int i = 0; i < 5; i++) Drum(kit.At(Vector3.zero), new Vector3(side * kit.Range(8f, 10f), 0f, -6f + i * 1.3f), i % 2 == 0 ? GRAY_TEAL : RUST, i % 2 == 1);
                Stand(kit, side, 10.6f, 0f, 6f, 24f); Ambulance(kit, true);
                Trees(kit, side, 14f, 28f, 0f, 4, burnt, 0.9f);
                break;
        }
    }

    private static void Spill(MeshKit kit, int side, float near, float far, float z, int count)
    {
        kit.At(Vector3.zero);
        for (int i = 0; i < count; i++) MedCrate(kit, new Vector3(side * kit.Range(near, far), 0f, z + kit.Range(-3f, 3f)), kit.Range(0f, 180f), kit.Range(0.65f, 0.95f), i % 2 == 0);
    }

    // Stage 18: everything that stood here lies down now, and all of it points up the road.
    private static void SecondConvoy(MeshKit kit, int side, int lot)
    {
        Color grass = new Color(0.27f, 0.31f, 0.24f);
        Land(kit, side, 0f, MUD, grass, 0.7f);
        FlatGrass(kit, side, 5.4f, 15f, 60, new Color(0.3f, 0.335f, 0.25f));
        kit.At(Vector3.zero);
        for (int i = 0; i < 3; i++) kit.Paint(WET).Spot(new Vector3(side * kit.Range(6.5f, 12f), 0.06f, kit.Range(-10f, 10f)), kit.Range(0.6f, 1.4f));
        if (lot != 1 && lot != 5) TrampledFence(kit, side * 7.4f, 0f);
        switch (lot)
        {
            case 0: // Pushed aside like furniture.
                kit.At(new Vector3(side * 11f, 0f, 1f), new Vector3(0f, side * 74f, 0f)); ConvoyTruck(kit, 1);
                Spill(kit, side, 8f, 11f, 7f, 4);
                break;
            case 1:
                kit.At(new Vector3(side * 10.6f, 1.2f, -3f), new Vector3(0f, side * 8f, side * -86f)); ConvoyTruck(kit, 0);
                Along(kit, side, 14f, 0f, 6f, 26f); ConvoyTruck(kit, 1);
                break;
            case 2:
            case 6: // Trees, too.
                for (int i = 0; i < 5; i++) { kit.At(new Vector3(side * kit.Range(9.5f, 20f), 0f, -11f + i * 4f), new Vector3(kit.Range(48f, 68f), 0f, 0f)); DeadTree(kit, kit.Range(4.5f, 6f)); }
                if (lot == 6) { kit.At(new Vector3(side * 9.4f, 0f, 2f), new Vector3(0f, side * 6f, 0f)); Car(kit, CARS[2], 1); }
                break;
            case 3:
                Board(kit, side, 13f, 6f, "CONVOY 2", 6.9f, 1.7f, 2.4f, TEAL, LINEN, 0.95f);
                Stand(kit, side, 17f, 0f, -3f); House(kit, 9.6f, 7f, WALLS[1] * 0.9f, ROOFS[0], 2);
                break;
            case 4: // The whole line of poles.
                for (int i = 0; i < 3; i++)
                {
                    kit.At(new Vector3(side * 10.4f, 0f, -11f + i * 8f), new Vector3(66f + i * 7f, side * kit.Range(-6f, 6f), 0f));
                    kit.Paint(WOOD * 0.8f).Bone(Vector3.zero, Vector3.up * 7f, 0.17f, 0.12f, 6).Slab(0f, 6.4f, 0f, 2f, 0.16f, 0.16f);
                }
                Trees(kit, side, 17f, 29f, 0f, 3, grass, 1f);
                break;
            case 5:
                Along(kit, side, 9f, 0f, -5f, 16f); Car(kit, CARS[0], 1);
                Along(kit, side, 10.4f, 0f, 1.4f, -12f); Car(kit, CARS[3], 2);
                Along(kit, side, 13.6f, 0f, 6f, 40f); Ambulance(kit, false);
                Rubble(kit, side, 7f, 13f, 0f, 6, WOOD);
                break;
            default:
                Stand(kit, side, 13f, 0f, -3f, side * -30f); Tent(kit, 5.6f, 8f, LINEN * 0.75f, true, 0.9f);
                Trees(kit, side, 17f, 29f, 0f, 3, grass, 1f);
                break;
        }
    }

    // Stage 19: people lived on both sides of this checkpoint. Now every herd in the city walks between them.
    private static void TheRow(MeshKit kit, int side, int lot)
    {
        const float G = 0.1f;
        Land(kit, side, G, BLACKTOP * 1.05f, BLACKTOP * 0.9f, 0.3f, true);
        Sidewalk(kit, side, 7.3f, CONCRETE * 0.85f);
        Litter(kit, side, 5.6f, 10f, 0.13f, 8);
        Stand(kit, side, 15.5f, G, 0f);
        Apartments(kit, 23.6f, 2 + (lot + 1) % 2 + (lot == 5 ? 1 : 0), 8f, FRONTS[lot % FRONTS.Length], lot % 3 == 0 ? 0.55f : 0.3f, lot == 2 || lot == 5);
        switch (lot)
        {
            case 0: // Furniture against the door.
                Stand(kit, side, 10.4f, G, 0f);
                for (int i = 0; i < 6; i++) kit.Paint(kit.Vary(i % 2 == 0 ? WOOD : PLANK * 0.8f, 0.18f)).Slab(new Vector3(-1.6f + i % 3 * 1.5f, 0.45f + i / 3 * 0.8f, kit.Range(-0.2f, 0.2f)), new Vector3(1.4f, 0.8f, 0.8f), new Vector3(kit.Range(-9f, 9f), kit.Range(-20f, 20f), kit.Range(-9f, 9f)));
                break;
            case 1:
            case 6:
                for (int i = 0; i < 2; i++) { Stand(kit, side, 9f, G, -5f + i * 9f, kit.Range(-8f, 8f)); Tent(kit, 3.6f, 3.6f, i == lot % 2 ? CANVAS : LINEN * 0.75f, false, i * 0.4f); }
                break;
            case 2:
                for (int i = 0; i < 6; i++) CrowdBarrier(kit.At(Vector3.zero), new Vector3(side * kit.Range(6.2f, 9.4f), G, -9f + i * 3.4f), 0f + kit.Range(-35f, 35f), 82f);
                break;
            case 3:
                Along(kit, side, 8.6f, G, -4f, 12f); Car(kit, CARS[4], 2);
                Along(kit, side, 9.2f, G, 4.4f, -28f); Car(kit, CARS[0], 1);
                break;
            case 4: // The name of the street, and what they did with it.
                Board(kit, side, 9.3f, -7f, "ROW CLOSED", 7f, 1.5f, 2.3f, BOARD, DARK, 0.8f);
                Stand(kit, side, 7.4f, G, 3f); Sandbags(kit, 5.6f, 4);
                break;
            case 5:
                Rubble(kit, side, 7.6f, 11f, G, 14, FRONTS[1]);
                break;
            default:
                Stand(kit, side, 9.2f, G, 4f, 80f); Ambulance(kit, true);
                for (int i = 0; i < 3; i++) Suitcase(kit.At(Vector3.zero), new Vector3(side * kit.Range(6f, 9f), G, -8f + i * 3f), CARS[i], kit.Range(0f, 180f), i == 1);
                break;
        }
    }

    // Stage 20: they put up speakers to calm the crowds. Something else uses them now.
    private static void EndOfTheRow(MeshKit kit, int side, int lot)
    {
        Color yard = new Color(0.29f, 0.315f, 0.315f), dark = new Color(0.23f, 0.255f, 0.25f);
        Land(kit, side, 0f, yard, dark, 0.4f);
        kit.At(Vector3.zero);
        for (int i = 0; i < 3; i++) kit.Paint(new Color(0.17f, 0.215f, 0.22f)).Spot(new Vector3(side * kit.Range(6.4f, 13f), 0.05f + i * 0.004f, kit.Range(-10f, 10f)), kit.Range(0.7f, 1.6f));
        kit.Paint(DARK * 1.6f).Bone(new Vector3(side * 6.6f, 0.08f, -HALF), new Vector3(side * 6.6f, 0.08f, HALF), 0.08f, 0.08f, 4);
        if (lot % 2 == 0)
        {
            kit.At(new Vector3(side * 8.6f, 0f, -3f), new Vector3(0f, 0f, side * 5f)); SpeakerMast(kit, 7.4f, 0.8f);
            kit.At(Vector3.zero).Lamplight(new Vector3(side * 8.4f, 0.03f, -3f), 2.8f, 0.14f);
        }
        switch (lot)
        {
            case 0:
                Stand(kit, side, 16f, 0f, 4f); RadioTower(kit, 11f, 0.9f);
                Stand(kit, side, 13f, 0f, 7f, 8f); Generator(kit, BOARD * 0.9f);
                break;
            case 1:
            case 5: // Dead screens. They used to say stay inside.
                Stand(kit, side, 12f, 0f, 0f, side * -38f);
                for (int i = -1; i <= 1; i += 2) kit.Paint(STEEL * 0.5f).Slab(i * 2.6f, 2.6f, -0.3f, 0.26f, 5.2f, 0.26f);
                kit.Paint(STEEL * 0.4f).Slab(0f, 4.1f, 0f, 7.6f, 3.6f, 0.4f);
                for (int i = 0; i < 6; i++) kit.Paint(kit.Vary(GLASS * (i == 3 ? 2.4f : 0.9f), 0.2f), i == 3 && lot == 1 ? 0.35f : 0f).Panel(new Vector3(-2.4f + i % 3 * 2.4f, 3.3f + i / 3 * 1.65f, 0.22f), Vector3.forward, 2.25f, 1.5f);
                Rubble(kit, side, 8f, 13f, 0f, 7, dark * 1.3f);
                Stand(kit, side, 20f, 0f, 1f); Apartments(kit, 16f, 3, 7f, FRONTS[2] * 0.8f, 0.4f, lot == 5);
                break;
            case 2:
                Stand(kit, side, 17f, 0f, 1f); Apartments(kit, 20f, 3, 7f, FRONTS[0] * 0.8f, 0.5f, true);
                Stand(kit, side, 10f, 0f, 7f, 20f); Car(kit, CARS[0], 2);
                break;
            case 3: // The relay.
                Stand(kit, side, 13f, 0f, 0f); Block(kit, 9f, 3.4f, 5f, PALE * 0.8f, TEAL * 0.8f);
                Panes(kit, new Vector3(-1.8f, 1.8f, 2.5f), Vector3.forward, 4f, 1.1f, 4, 0.55f);
                Door(kit, new Vector3(2.6f, 0f, 2.5f), Vector3.forward, STEEL * 0.6f, 2, false);
                Text(kit, "RELAY", new Vector3(-1.4f, 2.95f, 2.52f), Vector3.forward, 0.6f, LINEN);
                kit.Paint(LINEN * 0.7f).Lathe(new Vector3(2.4f, 3.9f, 0f), new Vector3(52f, 0f, 0f), Vector3.one, 10, false, new Vector2(0.2f, 0f), new Vector2(1.1f, 0.25f), new Vector2(1.5f, 0.65f));
                kit.At(Vector3.zero).Lamplight(new Vector3(side * 9f, 0.03f, side * -1.8f), 2.6f, 0.12f);
                break;
            case 4:
                for (int i = 0; i < 2; i++) { Stand(kit, side, 14f, 0f, 1f + i * 7.5f, kit.Range(-6f, 6f)); Tent(kit, 5.4f, 7f, CANVAS * 0.8f, true, 0.35f + i * 0.4f); }
                break;
            case 6:
                Along(kit, side, 13f, 0f, 6f, 28f); Trailer(kit, GRAY_TEAL * 0.9f, 8f, true);
                for (int i = 0; i < 4; i++) CrowdBarrier(kit.At(Vector3.zero), new Vector3(side * 10.8f, 0f, -9f + i * 3f), 90f + kit.Range(-20f, 20f), i % 2 * 80f);
                break;
            default:
                Stand(kit, side, 15f, 0f, -3f); RadioTower(kit, 9f, 0f);
                kit.At(new Vector3(side * 9f, 0.4f, 4f), new Vector3(84f, side * 30f, 0f)); SpeakerMast(kit, 6f, 0f);
                break;
        }
    }

    // Stage 21: the storm is over, and the avenue still looks like it leads somewhere safe.
    private static void HospitalRoad(MeshKit kit, int side, int lot)
    {
        const float G = 0.1f;
        Color lawn = new Color(0.31f, 0.38f, 0.23f);
        Land(kit, side, G, lawn, lawn * 1.12f, 0.6f, true);
        Sidewalk(kit, side, 7.3f, CONCRETE);
        for (int i = 0; i < 3; i++)
        {
            Stand(kit, side, 9.2f, G, -8.4f + i * 8.4f, kit.Range(0f, 360f));
            if ((lot + i) % 3 == 0) Tree(kit, 5f, LEAVES * 1.1f); else DeadTree(kit, 5.4f);
        }
        kit.At(Vector3.zero);
        for (int i = 0; i < 2; i++) kit.Paint(new Color(0.31f, 0.4f, 0.47f)).Spot(new Vector3(side * kit.Range(10f, 13f), G + 0.07f, kit.Range(-10f, 10f)), kit.Range(0.6f, 1.3f));
        switch (lot)
        {
            case 0:
                Board(kit, side, 12.4f, -5f, "HOSPITAL", 8.4f, 2f, 2.8f, TEAL, LINEN, 1.2f);
                Stand(kit, side, 19f, G, 4f); House(kit, 9f, 7f, WALLS[0], ROOFS[2], 1);
                break;
            case 1:
            case 5:
                Along(kit, side, 12f, G, -4f, lot == 1 ? 20f : 160f); Ambulance(kit, lot == 1);
                Along(kit, side, 13f, G, 4.6f, 8f); Ambulance(kit, false);
                Trees(kit, side, 18f, 30f, 0f, 4, LEAVES, 0.4f);
                break;
            case 2: // The pharmacy went first.
                Stand(kit, side, 16f, G, 0f); Block(kit, 17f, 3.8f, 7f, PALE, TEAL);
                Window(kit, new Vector3(-4.6f, 1.6f, 3.5f), Vector3.forward, 5f, 1.8f, 2);
                Window(kit, new Vector3(5.2f, 1.6f, 3.5f), Vector3.forward, 4f, 1.8f, 1);
                Door(kit, new Vector3(0.6f, 0f, 3.5f), Vector3.forward, TEAL, 2, true);
                Text(kit, "PHARMACY", new Vector3(-1f, 3.1f, 3.55f), Vector3.forward, 0.75f, TEAL * 0.8f, 0.05f);
                break;
            case 3:
                WardFence(kit, side * 11f, G, 0.15f);
                Stand(kit, side, 19f, G, 0f); HospitalWing(kit, 19f, 2, 7f, PALE, 0f, false);
                break;
            case 4: // A bus shelter for visitors.
                Stand(kit, side, 11.4f, G, -4.2f);
                kit.Paint(TEAL * 0.9f).Slab(0f, 2.5f, 0f, 5f, 0.14f, 1.9f);
                for (int i = -1; i <= 1; i += 2) kit.Paint(STEEL * 0.7f).Slab(i * 2.3f, 1.25f, -0.7f, 0.12f, 2.5f, 0.12f).Slab(i * 2.3f, 1.25f, 0.7f, 0.12f, 2.5f, 0.12f);
                kit.Paint(PLANK).Slab(0f, 0.5f, -0.4f, 3.6f, 0.1f, 0.5f);
                Wheelchair(kit, new Vector3(3.6f, 0f, 0.6f), 30f);
                Stand(kit, side, 19f, G, 3f); House(kit, 10f, 7f, WALLS[1], ROOFS[0], 1, true);
                break;
            case 6:
                Board(kit, side, 12f, 3f, "WARDS 1 TO 9", 10f, 1.8f, 2.6f, TEAL, LINEN, 0.95f);
                for (int i = 0; i < 3; i++) CrowdBarrier(kit, new Vector3(side * 11f, G, -9f + i * 2.8f), 90f + kit.Range(-6f, 6f));
                Trees(kit, side, 16f, 30f, 0f, 5, LEAVES, 0.4f);
                break;
            default:
                WardFence(kit, side * 11f, G, 0.05f);
                Stand(kit, side, 13f, G, -4f); Booth(kit, PALE, 0f);
                Stand(kit, side, 19f, G, 3f); Block(kit, 12f, 3.6f, 6f, WALLS[1], PALE * 0.8f);
                for (int i = 0; i < 3; i++) Window(kit, new Vector3(-3.6f + i * 3.4f, 1.8f, 3f), Vector3.forward, 2f, 1.2f, 1);
                break;
        }
    }

    // Stage 22: helmets and shields, all still in line. Nobody relieved them.
    private static void GuardCamp(MeshKit kit, int side, int lot)
    {
        Color dust = new Color(0.43f, 0.4f, 0.33f);
        Land(kit, side, 0f, dust, GRAVEL, 0.5f);
        for (int i = 0; i < 7; i++)
        {
            if (kit.Range(0f, 1f) < 0.18f) continue;
            RiotShield(kit.At(Vector3.zero), new Vector3(side * 6.7f, 0.02f, -10.5f + i * 3.4f), side * -90f + kit.Range(-7f, 7f), kit.Range(0f, 1f) < 0.15f ? -84f : -12f);
            if (i % 2 == 0) Helmet(kit, new Vector3(side * 7.5f, 0.02f, -10.4f + i * 3.4f), CANVAS * 1.2f);
        }
        switch (lot)
        {
            case 0:
            case 4:
                for (int i = 0; i < 3; i++) { Stand(kit, side, 12.6f, 0f, -8f + i * 8f); Tent(kit, 5.4f, 7f, kit.Vary(CANVAS, 0.08f), lot == 4 && i == 1, lot == 4 && i == 2 ? 0.7f : 0f); }
                Stand(kit, side, 22f, 0f, 0f); Watchtower(kit, 6f, CANVAS, 0f);
                break;
            case 1:
                Stand(kit, side, 11.6f, 0f, 0f); Watchtower(kit, 6.2f, CANVAS, 0f);
                Stand(kit, side, 8.8f, 0f, 0f); Sandbags(kit, 6f, 4);
                Stand(kit, side, 17f, 0f, 7f, 14f); Tent(kit, 5.4f, 7f, CANVAS, false);
                break;
            case 2:
                Board(kit, side, 11.4f, 2f, "TURN BACK", 8.8f, 2f, 2.6f, BOARD, DARK, 1.1f);
                for (int i = 0; i < 2; i++) { Stand(kit, side, 14f, 0f, -8f + i * 5f); Sandbags(kit, 4f, 3 + i); }
                Stand(kit, side, 18f, 0f, 6f, -10f); Tent(kit, 6f, 8f, CANVAS * 0.95f, false);
                break;
            case 3: // Trucks that were going to take them home.
                for (int i = 0; i < 2; i++)
                {
                    Along(kit, side, 11f + i * 4.4f, 0f, 3f + i, 0f); TruckCab(kit, CANVAS * 0.9f);
                    Along(kit, side, 11f + i * 4.4f, 0f, 0.9f + i, 0f); Trailer(kit, CANVAS, 7f, false);
                }
                break;
            case 5: // Roll call.
                Stand(kit, side, 13f, 0f, 0f);
                kit.Paint(LINEN * 0.85f).Slab(0f, 2f, 0f, 9f, 2.8f, 0.16f);
                for (int i = -1; i <= 1; i += 2) kit.Paint(WOOD).Slab(i * 4.2f, 1.7f, -0.15f, 0.2f, 3.4f, 0.2f);
                Text(kit, "HOLD", new Vector3(0f, 2.75f, 0.1f), Vector3.forward, 0.8f, DARK * 2f);
                for (int i = 0; i < 24; i++) kit.Paint(DARK * 2.5f).Panel(new Vector3(-3.9f + i % 12 * 0.7f, 1.75f - i / 12 * 0.65f, 0.1f), Vector3.forward, 0.09f, 0.45f, kit.Range(-5f, 5f));
                Stand(kit, side, 19f, 0f, -4f); Tent(kit, 6f, 8f, CANVAS, true);
                break;
            case 6:
                for (int i = 0; i < 3; i++) Container(kit.At(Vector3.zero), new Vector3(side * 12f, i == 2 ? 2.6f : 0f, -6f + i % 2 * 7f), i == 1 ? CANVAS : GRAY_TEAL, i == 1 ? 1 : 0, 90f);
                Stand(kit, side, 10.6f, 0f, 9f, 20f); Generator(kit, CANVAS * 0.9f);
                break;
            default:
                ChainFence(kit, side * 9.6f, -HALF, HALF, 0f, 0.1f);
                for (int i = 0; i < 2; i++) { Stand(kit, side, 14.6f, 0f, -5f + i * 9f); Tent(kit, 6f, 8f, CANVAS * (0.92f + i * 0.1f), i == 0); }
                break;
        }
    }

    // Stage 23: the order, posted everywhere, and the things people put down when they read it.
    private static void LastOrder(MeshKit kit, int side, int lot)
    {
        const float G = 0f;
        Land(kit, side, G, CONCRETE * 0.82f, GRAVEL * 0.9f, 0.4f);
        WardFence(kit, side * 9f, G, lot == 4 ? 0.3f : 0.05f);
        kit.At(Vector3.zero);
        for (int i = 0; i < 7; i++)
        {
            var at = new Vector3(side * kit.Range(9.6f, 11f), G + 0.02f, -10.5f + i * 3.2f + kit.Range(-0.8f, 0.8f));
            if ((i + lot) % 3 == 0) Suitcase(kit, at, CARS[(i + lot) % CARS.Length], kit.Range(0f, 180f), i % 2 == 0);
            else Shoes(kit, at, i % 2 == 0 ? WOOD * 0.8f : CARS[i % CARS.Length] * 0.8f);
        }
        // Notices tied to the wire, facing out.
        for (int i = 0; i < 3; i++) kit.Paint(kit.Vary(PAPER * 1.05f, 0.08f)).Panel(new Vector3(side * 8.92f, 1.35f, -9f + i * 7f + kit.Range(-1f, 1f)), Vector3.right * -side, 0.55f, 0.75f, kit.Range(-9f, 9f));
        switch (lot)
        {
            case 0:
                Notice(kit, side, 14f, "NOBODY", "LEAVES");
                break;
            case 1:
            case 5:
                Stand(kit, side, 18f, G, 0f); HospitalWing(kit, 21f, 2, 7f, lot == 1 ? PALE : WALLS[0], 0f, true);
                break;
            case 2:
                Stand(kit, side, 15f, G, 0f); Watchtower(kit, 6f, PALE * 0.85f, 0f);
                Stand(kit, side, 20f, G, 7f); Tent(kit, 6f, 8f, LINEN * 0.85f, true, 0.4f);
                break;
            case 3:
                Notice(kit, side, 13.6f, "BY ORDER", "STAY IN");
                break;
            case 4: // One place where they got through.
                Rubble(kit, side, 9.4f, 13f, G, 6, STEEL * 0.7f);
                for (int i = 0; i < 4; i++) Wheelchair(kit.At(Vector3.zero), new Vector3(side * kit.Range(11f, 14f), G, -7f + i * 3.4f), kit.Range(0f, 360f), i == 1 ? 84f : 0f);
                Stand(kit, side, 20f, G, 0f); Block(kit, 16f, 4f, 6f, PALE * 0.9f, TEAL * 0.9f);
                for (int i = 0; i < 4; i++) Window(kit, new Vector3(-5.6f + i * 3.7f, 1.9f, 3f), Vector3.forward, 2.2f, 1.4f, 1 + i % 2);
                break;
            case 6:
                for (int i = 0; i < 3; i++) { Stand(kit, side, 15f, G, -8f + i * 8f); Tent(kit, 5.6f, 7f, LINEN * 0.85f, i != 1, i == 2 ? 0.6f : 0f); }
                break;
            default:
                for (int row = 0; row < 2; row++) for (int i = 0; i < 5; i++) Bed(kit.At(Vector3.zero), new Vector3(side * (13f + row * 3f), G, -8f + i * 3.8f), side * -90f + kit.Range(-10f, 10f), row == 1 && i == 2 ? 78f : 0f);
                Trees(kit, side, 20f, 30f, 0f, 3, LEAVES, 0.8f);
                break;
        }
    }

    // A long wall with two lines of writing.
    private static void Notice(MeshKit kit, int side, float x, string top, string bottom)
    {
        kit.At(new Vector3(side * x, 0f, 1f), new Vector3(0f, side * -90f - side * 48f, 0f));
        kit.Paint(PALE).Slab(0f, 2.6f, 0f, 11f, 5.2f, 0.5f);
        kit.Paint(PALE * 0.7f).Slab(0f, 5.3f, 0f, 11.3f, 0.25f, 0.8f).Slab(0f, 0.3f, 0f, 11.3f, 0.6f, 0.9f);
        Text(kit, top, new Vector3(0f, 3.8f, 0.26f), Vector3.forward, 1.35f, DARK * 2f, 0.04f);
        Text(kit, bottom, new Vector3(0f, 1.8f, 0.26f), Vector3.forward, 1.35f, DARK * 2f, 0.04f);
        kit.At(Vector3.zero);
        Trees(kit, side, 20f, 30f, 0f, 3, LEAVES, 0.8f);
    }

    // Stage 24: the third convoy made it. It was unloaded, stacked and counted, and nobody came to collect it.
    private static void SupplyYard(MeshKit kit, int side, int lot)
    {
        Color yard = new Color(0.31f, 0.33f, 0.35f);
        Land(kit, side, 0.02f, yard, yard * 0.88f, 0.3f);
        if (lot % 2 == 1)
        {
            Stand(kit, side, 8f, 0f, 1f, -side * 45f); FloodMast(kit, 6.8f, 0.9f);
            kit.At(Vector3.zero).Lamplight(new Vector3(side * 8f, 0.05f, 0f), 2.9f, 0.17f);
        }
        switch (lot)
        {
            case 0:
            case 4:
                for (int i = 0; i < 2; i++) { Along(kit, side, 9.6f + i * 4.4f, 0f, 2.6f + i * 1.5f, 180f); ConvoyTruck(kit, i == lot / 4 ? 1 : 0); }
                Stand(kit, side, 9.4f, 0f, -7f); MedStack(kit, 5.4f, 3);
                break;
            case 1:
                Stand(kit, side, 14f, 0f, 0f);
                for (int row = 0; row < 3; row++) { MedStack(kit.At(new Vector3(side * (12f + row * 1.6f), 0f, 0f), new Vector3(0f, side * -90f, 0f)), 12f - row * 2f, 3 + row % 2); }
                break;
            case 2: // Kept cold for years, by a generator that would not quit.
                for (int i = 0; i < 2; i++)
                {
                    Container(kit.At(Vector3.zero), new Vector3(side * 11.4f, 0f, -5f + i * 7.4f), LINEN * 0.92f, i, 90f);
                    Cross(kit, new Vector3(side * 10.1f, 1.4f, -5f + i * 7.4f), Vector3.right * -side, 1.5f, TEAL);
                }
                Stand(kit, side, 9.4f, 0f, 9.6f); Generator(kit, BOARD * 0.9f);
                Stand(kit, side, 19f, 0f, 0f); Warehouse(kit, 18f, 4.8f, 7f, GRAY_TEAL, 3, 1);
                break;
            case 3:
                for (int i = 0; i < 2; i++) { Stand(kit, side, 14f, 0f, -5f + i * 9f); Tent(kit, 6.4f, 9f, LINEN * 0.85f, true, 0f, 0.6f); kit.At(Vector3.zero).Lamplight(new Vector3(side * 8.2f, 0.05f, -5f + i * 9f), 2f, 0.09f); }
                break;
            case 5:
                Board(kit, side, 12f, 5f, "CONVOY 3", 7.2f, 1.8f, 2.6f, TEAL, LINEN, 1f);
                Stand(kit, side, 11f, 0f, -5f, 12f); Forklift(kit, BOARD, 0.8f);
                MedCrate(kit, new Vector3(0f, 0.85f, 1.5f), 0f, 0.95f);
                Stand(kit, side, 13f, 0f, 0f); MedStack(kit, 5f, 2);
                break;
            case 6:
                Stand(kit, side, 18f, 0f, 0f); HospitalWing(kit, 21f, 2, 7f, PALE * 0.9f, 0.55f, false);
                Along(kit, side, 9.8f, 0f, -6f, 90f); Ambulance(kit, false);
                break;
            default:
                Stand(kit, side, 16f, 0f, 0f); Warehouse(kit, 20f, 5f, 8f, LINEN * 0.75f, 4, 2);
                Spill(kit, side, 9.4f, 11.4f, 6f, 5);
                break;
        }
    }

    // Stage 25: the wall. The gate stands open, because the last ones to hold it are waiting on the road.
    private static void LastGate(MeshKit kit, int side, int lot)
    {
        Color ground = new Color(0.32f, 0.325f, 0.335f), concrete = new Color(0.42f, 0.43f, 0.445f);
        Land(kit, side, 0f, ground, ground * 0.86f, 0.3f);
        ConcreteWall(kit, side * 13f, -HALF, HALF, 5.4f, concrete, lot == 5 ? 6 : -1);
        switch (lot)
        {
            case 0:
            case 4: // A gate tower, and its steel leaf swung back along the road.
                Stand(kit, side, 10f, 0f, 3f); Watchtower(kit, 7f, concrete, 0.95f);
                kit.At(new Vector3(side * 7f, 0f, -4.4f), new Vector3(0f, side * 6f, 0f));
                kit.Paint(STEEL * 0.62f).Slab(0f, 2.3f, 0f, 0.24f, 4.4f, 6.4f);
                for (int face = -1; face <= 1; face += 2) for (int i = 0; i < 4; i++) kit.Paint(STEEL * 0.8f).Panel(new Vector3(face * 0.14f, 2.3f, -2.4f + i * 1.6f), Vector3.right * face, 0.16f, 4.4f);
                kit.Paint(BOARD).Panel(new Vector3(-side * 0.16f, 1.4f, 0f), Vector3.right * -side, 6f, 0.5f);
                kit.At(Vector3.zero).Lamplight(new Vector3(side * 6.9f, 0.03f, 3f), 3f, 0.22f);
                break;
            case 1:
            case 6:
                Stand(kit, side, 7.8f, 0f, -4f, -side * 45f); FloodMast(kit, 7f, 0.95f);
                kit.At(Vector3.zero).Lamplight(new Vector3(side * 7.8f, 0.03f, -5f), 3.2f, 0.24f);
                Stand(kit, side, 8.6f, 0f, 4f); Sandbags(kit, 5f, 4);
                for (int i = 0; i < 4; i++) RiotShield(kit, new Vector3(-1.8f + i * 1.2f, 0f, 0.75f), kit.Range(-6f, 6f));
                break;
            case 2:
                kit.At(new Vector3(side * 12.7f, 3.4f, 0f), new Vector3(0f, side * -90f, 0f));
                kit.Paint(LINEN * 0.9f).Slab(0f, 0f, 0f, 11.4f, 2f, 0.14f);
                Text(kit, "QUARANTINE", new Vector3(0f, 0f, 0.09f), Vector3.forward, 1.25f, DARK * 2f, 0.03f);
                Stand(kit, side, 9f, 0f, -6f, 8f); Booth(kit, concrete, 0.6f);
                break;
            case 3:
                for (int i = 0; i < 3; i++) { Stand(kit, side, 9f, 0f, -7.5f + i * 7f); Sandbags(kit, 4f, 3 + i % 2); }
                Along(kit, side, 10f, 0f, 11f, 4f); TruckCab(kit, CANVAS * 0.8f);
                break;
            case 5: // Something came through from the inside.
                Rubble(kit, side, 8f, 12f, 0f, 14, concrete);
                Stand(kit, side, 9f, 0f, -6f, 40f); Car(kit, CARS[1], 2);
                break;
            default:
                for (int i = 0; i < 5; i++) RoadsideArt.AddBarrier(kit.At(Vector3.zero), new Vector3(side * 7.4f, 0f, -9f + i * 4.2f), kit.Range(-4f, 4f) + (side > 0 ? 0f : 180f), i % 2 == 0);
                for (int i = 0; i < 4; i++) { kit.At(new Vector3(side * 10f, 0f, -7f + i * 4.4f)); HelmetPole(kit, 1.7f, CANVAS * 1.2f); }
                break;
        }
    }

    // Stage 26: nobody has walked here for years, and the city did not wait.
    private static void PastTheLine(MeshKit kit, int side, int lot)
    {
        const float G = 0.02f;
        Color grass = new Color(0.35f, 0.37f, 0.25f), green = new Color(0.28f, 0.34f, 0.21f);
        Land(kit, side, G, grass, green, 1f);
        Tufts(kit, side, 5.3f, 9f, G, 5, 0.6f, grass * 1.25f);
        switch (lot)
        {
            case 0:
            case 3:
            case 6:
                Stand(kit, side, 16f, G, 0f); Apartments(kit, 19f, lot == 3 ? 2 : 3, 8f, FRONTS[(lot + 1) % FRONTS.Length], 0.15f, lot != 0);
                Ivy(kit, new Vector3(-5f, 0f, 4f), Vector3.forward, 9f, 8f, 26, green * 1.1f);
                Ivy(kit, new Vector3(6f, 0f, 4f), Vector3.forward, 5f, 4.5f, 12, green);
                Stand(kit, side, 16f, lot == 3 ? 5.4f : 5.8f, side * 6f); if (lot != 0) Tree(kit, 5f, green * 1.15f);
                Stand(kit, side, 9f, -0.22f, -5f, 65f); Car(kit, Color.Lerp(CARS[lot % CARS.Length], RUST, 0.4f), 0);
                for (int i = 0; i < 2; i++) Bush(kit.At(Vector3.zero), new Vector3(side * kit.Range(8f, 11f), G, kit.Range(-9f, 10f)), kit.Range(0.6f, 1f), green * 1.15f);
                break;
            case 1:
            case 5: // Traffic that never moved again.
                for (int i = 0; i < 3; i++) { Along(kit, side, 8.4f + i % 2 * 2.6f, -0.24f, -8f + i * 7.4f, kit.Range(-20f, 20f)); Car(kit, Color.Lerp(CARS[(i + lot) % CARS.Length], RUST, 0.45f), i == 1 ? 1 : 0, i == 3); }
                for (int i = 0; i < 3; i++) Bush(kit.At(Vector3.zero), new Vector3(side * kit.Range(7.6f, 11.5f), G, -8f + i * 7f), kit.Range(0.5f, 0.9f), green * 1.2f);
                Trees(kit, side, 14f, 28f, 0f, 3, green * 1.1f, 0.1f);
                break;
            case 2:
                Trees(kit, side, 9.5f, 27f, 0f, 4, green * 1.1f, 0.12f);
                for (int i = 0; i < 3; i++) Bush(kit.At(Vector3.zero), new Vector3(side * kit.Range(8f, 14f), G, kit.Range(-11f, 11f)), kit.Range(0.7f, 1.3f), green * 1.2f);
                break;
            case 4: // The playground.
                kit.At(new Vector3(side * 11f, G, -2f), new Vector3(0f, 20f, 0f));
                kit.Paint(FADED_RED * 0.9f).Bone(new Vector3(-2f, 2.4f, 0f), new Vector3(2f, 2.4f, 0f), 0.07f, 0.07f, 4);
                for (int x = -1; x <= 1; x += 2) for (int z = -1; z <= 1; z += 2) kit.Bone(new Vector3(x * 2.1f, 0f, z * 0.9f), new Vector3(x * 2f, 2.4f, 0f), 0.07f, 0.07f, 4);
                for (int i = 0; i < 2; i++) for (int rope = -1; rope <= 1; rope += 2) kit.Paint(STEEL).Bone(new Vector3(i * 1.6f - 0.8f + rope * 0.25f, 2.4f, 0f), new Vector3(i * 1.6f - 0.8f + rope * 0.25f, 0.6f, 0.2f), 0.025f, 0.025f, 3).Slab(i * 1.6f - 0.8f, 0.58f, 0.2f, 0.6f, 0.06f, 0.28f);
                kit.At(new Vector3(side * 12f, G, 6f), new Vector3(0f, side * -60f, 0f));
                kit.Paint(BOARD).Slab(new Vector3(0f, 1.1f, 0.6f), new Vector3(0.8f, 0.1f, 3.2f), new Vector3(36f, 0f, 0f)).Paint(STEEL * 0.8f).Slab(0f, 1f, -0.9f, 0.7f, 2f, 0.12f);
                Trees(kit, side, 16f, 28f, 0f, 4, green * 1.1f, 0.1f);
                break;
            default:
                Stand(kit, side, 15f, G, 0f); House(kit, 9.6f, 7f, WALLS[3], ROOFS[1], 2);
                Ivy(kit, new Vector3(-2.6f, 0f, 3.6f), Vector3.forward, 5f, 3.4f, 26, green * 1.1f);
                Stand(kit, side, 15.6f, 0f, 2.6f); Tree(kit, 8.5f, green * 1.15f); // Through the roof.
                Trees(kit, side, 21f, 30f, 0f, 2, green, 0.1f);
                break;
        }
    }

    // Stage 27: the ward where the first of them lay. They rolled everyone else outside.
    private static void WardOne(MeshKit kit, int side, int lot)
    {
        const float G = 0.1f;
        Color lawn = new Color(0.31f, 0.32f, 0.27f);
        Land(kit, side, G, lawn, PALE * 0.72f, 0.4f, true);
        Sidewalk(kit, side, 7.3f, PALE * 0.9f);
        switch (lot)
        {
            case 0:
            case 4:
                Stand(kit, side, 17f, G, 0f); HospitalWing(kit, 21f, 2, 7f, PALE * 0.95f, 0f, lot == 4);
                for (int i = 0; i < 4; i++) Bed(kit.At(Vector3.zero), new Vector3(side * kit.Range(8.6f, 10.6f), G, (i < 2 ? -10f : 4f) + i % 2 * 3.6f), side * -90f + kit.Range(-25f, 25f), i == 3 ? 80f : 0f);
                break;
            case 1: // Rows of them, as if the lawn were another ward.
                for (int row = 0; row < 3; row++) for (int i = 0; i < 5; i++) if ((row * 5 + i) % 7 != 4) Bed(kit.At(Vector3.zero), new Vector3(side * (9.4f + row * 3.2f), G, -9.4f + i * 4.5f), side * -90f + kit.Range(-5f, 5f));
                break;
            case 2:
                Board(kit, side, 11.4f, 3f, "PATIENT 0", 9f, 2.1f, 2.4f, LINEN, TEAL * 0.8f, 1.15f);
                for (int i = 0; i < 4; i++) Wheelchair(kit, new Vector3(side * kit.Range(8.4f, 12f), G, -9f + i * 3f), kit.Range(0f, 360f), i == 2 ? 82f : 0f);
                Trees(kit, side, 16f, 28f, 0f, 4, lawn, 0.8f);
                break;
            case 3:
                Stand(kit, side, 16f, G, 0f); Block(kit, 18f, 4f, 7f, FRONTS[1], TEAL * 0.8f);
                for (int i = 0; i < 5; i++) if (i != 2) Window(kit, new Vector3(-7f + i * 3.5f, 1.9f, 3.5f), Vector3.forward, 2.2f, 1.5f, i % 3);
                Door(kit, new Vector3(0f, 0f, 3.5f), Vector3.forward, TEAL, 2, true);
                Text(kit, "WARD 1", new Vector3(0f, 3.2f, 3.55f), Vector3.forward, 0.85f, TEAL * 0.8f);
                Along(kit, side, 10f, G, 7f, 150f); Ambulance(kit, true);
                break;
            case 5: // Their files, thrown out of the window.
                Stand(kit, side, 17f, G, 0f); HospitalWing(kit, 20f, 3, 7f, FRONTS[1], 0f, false);
                Litter(kit.At(Vector3.zero), side, 6f, 12f, 0.14f, 12);
                for (int i = 0; i < 24; i++) kit.Paint(kit.Vary(LINEN, 0.1f)).Slab(new Vector3(side * kit.Range(8f, 12.4f), G + 0.05f, kit.Range(-6f, 6f)), new Vector3(0.32f, 0.03f, 0.42f), new Vector3(0f, kit.Range(0f, 180f), 0f));
                break;
            case 6:
                for (int i = 0; i < 3; i++) { Stand(kit, side, 12.4f, G, -8f + i * 8f); Tent(kit, 5.6f, 7f, LINEN * 0.85f, true, i * 0.3f); }
                break;
            default:
                Trees(kit, side, 9.5f, 28f, 0f, 6, lawn, 0.8f);
                for (int i = 0; i < 3; i++) Bed(kit, new Vector3(side * kit.Range(8.6f, 12f), G, -7f + i * 6f), kit.Range(0f, 360f), i == 1 ? 82f : 0f);
                Board(kit, side, 12.6f, 9f, "PATIENT 0", 7.2f, 1.7f, 2f, LINEN, TEAL * 0.8f, 0.9f);
                break;
        }
    }

    // Stage 28: the building. It never left.
    private static void TheBuilding(MeshKit kit, int side, int lot)
    {
        const float G = 0.05f;
        Color paving = new Color(0.33f, 0.34f, 0.36f), facade = new Color(0.43f, 0.45f, 0.465f);
        Land(kit, side, G, paving, paving * 0.86f, 0.25f, true);
        Sidewalk(kit, side, 7.3f, PALE * 0.75f);
        bool isLow = lot == 3 || lot == 6;
        Stand(kit, side, 16f, G, 0f);
        HospitalWing(kit, 24.6f, isLow ? 2 : 3, 8f, kit.Vary(facade, 0.05f), lot % 4 == 0 ? 0.45f : lot == 2 ? 0.3f : 0f, lot % 3 == 1, lot % 2 == 0);
        if (lot % 2 == 0) kit.At(Vector3.zero).Lamplight(new Vector3(side * 8.6f, G + 0.1f, 0f), 2.4f, 0.12f);
        switch (lot)
        {
            case 1:
            case 5: // The bridge between the wings. It ends well before the road.
                Stand(kit, side, 9.9f, 3.9f, 2f);
                kit.Paint(facade * 0.85f).Slab(0f, 0f, 0f, 3f, 0.4f, 4.6f).Slab(0f, 2.5f, -0.4f, 3f, 0.3f, 3.8f);
                for (int face = -1; face <= 1; face += 2) for (int i = 0; i < 3; i++) kit.Paint(i == 2 ? DARK : GLASS * 1.5f).Slab(face * 1.42f, 1.25f, -1.6f + i * 1.35f, 0.08f, 2.2f, 1.2f);
                Rebar(kit, new Vector3(0f, 0f, 2.6f), 2.6f, 0.3f, 0.9f, 7);
                Rubble(kit, side, 7.8f, 10f, G, 8, facade);
                break;
            case 0:
                for (int i = 0; i < 3; i++) Wheelchair(kit.At(Vector3.zero), new Vector3(side * 8.8f, G, 5f + i * 1.3f), side * -90f + kit.Range(-10f, 10f));
                break;
            case 2:
                Along(kit, side, 9.4f, G, -7f, 176f); Ambulance(kit, true);
                Bed(kit.At(Vector3.zero), new Vector3(side * 9f, G, -2.4f), 14f);
                break;
            case 3:
                Stand(kit, side, 9.4f, G, 3f); Generator(kit, BOARD * 0.8f);
                Duct(kit.At(Vector3.zero), 0.45f, LINEN * 0.85f, new Vector3(side * 9.6f, 0.5f, 0.6f), new Vector3(side * 9.2f, 0.5f, -5f), new Vector3(side * 11.8f, 2.4f, -8f));
                break;
            case 4:
                for (int i = 0; i < 5; i++) RiotShield(kit.At(Vector3.zero), new Vector3(side * 8.4f, G, 4f + i * 1.2f), side * -90f, i == 3 ? -84f : -12f);
                break;
            case 6:
                Stand(kit, side, 9.4f, G, -6.6f, 6f); Tent(kit, 4.4f, 4.4f, LINEN * 0.8f, true, 0.2f, 0.5f);
                break;
            default: // They sealed it from the outside.
                Stand(kit, side, 11.75f, G, 0f); Text(kit, "PATIENT 0", new Vector3(0f, 3.4f, 0f), Vector3.forward, 1.6f, LINEN * 1.1f);
                for (int i = 0; i < 4; i++) RoadsideArt.AddBarrier(kit.At(Vector3.zero), new Vector3(side * 8.6f, G, -6f + i * 4f), kit.Range(-5f, 5f) + (side > 0 ? 0f : 180f), i == 1);
                break;
        }
    }

    // Stage 29: the lamps still burn, one after the other, all the way to the door.
    private static void LongNight(MeshKit kit, int side, int lot)
    {
        const float G = 0.1f;
        Color park = new Color(0.25f, 0.28f, 0.27f);
        Land(kit, side, G, park, park * 1.14f, 0.5f, true);
        Sidewalk(kit, side, 7.3f, CONCRETE * 0.8f);
        // Two to a piece, always at the same distance, so they make one line up the road.
        for (int i = -1; i <= 1; i += 2)
        {
            kit.At(new Vector3(side * 9f, G, i * 6.25f)); Streetlight(kit, 6f, 1f, true);
            kit.At(Vector3.zero).Lamplight(new Vector3(side * 9.6f, G + 0.03f, i * 6.25f - 1.5f), 2.1f, 0.24f);
        }
        switch (lot)
        {
            case 0:
            case 4: // An empty bench under a lamp.
                Stand(kit, side, 10f, G, -1f);
                kit.Paint(PLANK * 0.8f).Slab(0f, 0.55f, 0f, 2.6f, 0.1f, 0.6f).Slab(new Vector3(0f, 1f, -0.32f), new Vector3(2.6f, 0.5f, 0.08f), new Vector3(-12f, 0f, 0f));
                for (int i = -1; i <= 1; i += 2) kit.Paint(STEEL * 0.5f).Slab(i, 0.27f, 0f, 0.12f, 0.54f, 0.5f);
                Trees(kit, side, 13f, 28f, 0f, 6, park * 1.05f, 0.4f);
                break;
            case 1:
            case 5:
                Stand(kit, side, 17f, G, 0f); Apartments(kit, 20f, 2 + lot / 5, 7f, FRONTS[lot % FRONTS.Length] * 0.85f, 0.4f);
                break;
            case 2:
                Board(kit, side, 12f, 1f, "WARD 1", 6f, 1.8f, 2.4f, TEAL, LINEN, 1.1f);
                Trees(kit, side, 15f, 28f, 0f, 5, park * 1.05f, 0.4f);
                break;
            case 3:
                Along(kit, side, 11f, G, 0f, 4f); Ambulance(kit, false);
                Stand(kit, side, 20f, G, 0f); HospitalWing(kit, 19f, 2, 7f, PALE * 0.8f, 0f, false);
                break;
            case 6: // The people who waited outside left things here for the ones inside.
                Stand(kit, side, 11f, G, 0f);
                kit.Paint(PALE * 0.8f).Slab(0f, 0.6f, -0.6f, 8f, 1.2f, 0.4f);
                for (int i = 0; i < 9; i++) kit.Paint(kit.Vary(i % 3 == 0 ? LINEN : CARS[i % CARS.Length], 0.1f)).Slab(new Vector3(-3.6f + i * 0.9f, 0.2f, 0.1f + kit.Range(-0.2f, 0.4f)), new Vector3(0.4f, 0.4f, 0.12f), new Vector3(-16f, kit.Range(-15f, 15f), 0f));
                for (int i = 0; i < 7; i++) kit.Paint(LINEN, 0.75f).Slab(-3.2f + i * 1.05f, 0.14f, 0.95f, 0.12f, 0.28f, 0.12f);
                kit.At(Vector3.zero).Lamplight(new Vector3(side * 10f, 0.2f, 0f), 2.4f, 0.12f);
                Trees(kit, side, 14f, 28f, 0f, 5, park * 1.05f, 0.4f);
                break;
            default:
                Trees(kit, side, 10.5f, 28f, 0f, 7, park * 1.05f, 0.45f);
                break;
        }
    }

    // Stage 30: where it began. Everything is the color of ash, and nothing moves but one.
    private static void GroundZero(MeshKit kit, int side, int lot)
    {
        Color dust = ASH * 0.86f, bone = new Color(0.5f, 0.495f, 0.48f), dark = new Color(0.3f, 0.3f, 0.3f);
        Land(kit, side, 0f, dust, ASH * 0.74f, 0.6f);
        kit.At(Vector3.zero);
        for (int i = 0; i < 3; i++) Heap(kit, new Vector3(side * kit.Range(6.9f, 9f), -0.05f, -8f + i * 8f + kit.Range(-2f, 2f)), kit.Range(0.9f, 1.5f), kit.Range(0.25f, 0.5f), ASH);
        switch (lot)
        {
            case 0:
            case 4: // The atrium. Its ribs still stand.
                for (int i = 0; i < 5; i++)
                {
                    float z = -10f + i * 5f, high = i == 2 ? 4f : 8.4f;
                    kit.At(Vector3.zero).Paint(dark).Bone(new Vector3(side * 10f, 0f, z), new Vector3(side * 10.6f, high * 0.62f, z), 0.26f, 0.22f, 5);
                    if (i == 2) { Rebar(kit, new Vector3(side * 10.6f, 2.5f, z), 0.4f, 0.4f, 0.9f, 5); continue; }
                    kit.Paint(dark).Bone(new Vector3(side * 10.6f, high * 0.62f, z), new Vector3(side * 13.6f, high, z), 0.22f, 0.18f, 5).Bone(new Vector3(side * 13.6f, high, z), new Vector3(side * 18f, high * 1.08f, z), 0.18f, 0.16f, 5);
                    if (i < 4 && i != 1) kit.Paint(dark * 1.2f).Bone(new Vector3(side * 13.6f, high, z), new Vector3(side * 13.6f, high, z + 5f), 0.09f, 0.09f, 4);
                }
                Stand(kit, side, 21f, 0f, 0f); HospitalWing(kit, 22f, 2, 6f, bone * 0.92f, 0f, false);
                Rubble(kit, side, 10f, 16f, 0f, 12, bone);
                break;
            case 1:
            case 5: // Containment, torn open from the inside.
                Stand(kit, side, 13f, 0f, 1f, lot == 1 ? 8f : -10f); Tent(kit, 8f, 9f, LINEN * 0.95f, true, lot == 1 ? 0.3f : 0.6f);
                Duct(kit.At(Vector3.zero), 0.6f, LINEN * 0.9f, new Vector3(side * 8.4f, 0.5f, 9f), new Vector3(side * 8.2f, 0.5f, 4f), new Vector3(side * 9.6f, 0.9f, 0f));
                Stand(kit, side, 10f, 0f, -8f, 12f); Generator(kit, bone * 0.9f);
                break;
            case 2:
            case 6: // The rest of the building came down.
                Heap(kit, new Vector3(side * 14f, 0f, -3f), 5.5f, 3.4f, bone * 0.85f);
                Heap(kit, new Vector3(side * 13f, 0f, 6.5f), 4f, 2.2f, bone * 0.75f);
                for (int i = 0; i < 5; i++) kit.Paint(kit.Vary(bone, 0.08f)).Slab(new Vector3(side * kit.Range(10.5f, 16f), kit.Range(1f, 2.8f), kit.Range(-7f, 7f)), new Vector3(3.4f, 0.35f, 2.4f), new Vector3(kit.Range(-40f, 40f), kit.Range(0f, 180f), kit.Range(-30f, 30f)));
                Rebar(kit, new Vector3(side * 14f, 2.6f, -2f), 5f, 4f, 1.8f, 12);
                Stand(kit, side, 22f, 0f, 2f); Apartments(kit, 17f, 3, 6f, bone * 0.9f, 0f, true);
                break;
            case 3:
                Board(kit, side, 10.6f, 4f, "WARD 0", 6f, 1.9f, 1.6f, LINEN, dark, 1.1f);
                for (int i = 0; i < 4; i++) Bed(kit, new Vector3(side * kit.Range(9.6f, 12f), 0f, -9f + i * 3.4f), kit.Range(0f, 360f), i % 2 * 80f);
                Trees(kit, side, 15f, 28f, 0f, 4, ASH, 1f);
                break;
            default:
                Along(kit, side, 10f, 0f, 3f, 24f); ConvoyTruck(kit, 1);
                Trees(kit, side, 12f, 27f, 0f, 5, ASH, 1f);
                Rubble(kit, side, 8f, 14f, 0f, 9, bone);
                break;
        }
    }
    #endregion
}
