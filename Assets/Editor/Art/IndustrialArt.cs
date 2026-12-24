using System.Text;
using UnityEditor;
using UnityEngine;
using static SectorArt;
using static SceneryKit;

/// <summary>
/// The Industrial Corridor. Stages 6 to 10 reopen the fuel route, from a cold dawn to the burning depot. Stages 11 to 15
/// hunt the Foreman through the night, until first light over his building site.
/// </summary>
public static class IndustrialArt
{
    private static readonly Sector ROUTE = new Sector { name = "Industrial", biome = "Biome_Industrial", first = 6, last = 10, light = Light, ground = Ground, divider = Divider, build = Build, canTurn = CanTurn, roadside = Roadside };
    private static readonly Sector NIGHT = new Sector { name = "Industrial", biome = "Biome_IndustrialDusk", first = 11, last = 15, light = Light, ground = Ground, divider = Divider, build = Build, canTurn = CanTurn, roadside = Roadside };

    private static readonly Color GRAVEL = new Color(0.4f, 0.38f, 0.35f), SLAB = new Color(0.4f, 0.405f, 0.4f), WEED = new Color(0.36f, 0.37f, 0.24f), CINDER = new Color(0.2f, 0.19f, 0.19f), CLAY = new Color(0.37f, 0.32f, 0.27f);
    private static readonly Color BRICK = new Color(0.4f, 0.27f, 0.22f), PLASTER = new Color(0.45f, 0.45f, 0.42f), WATER = new Color(0.14f, 0.19f, 0.21f), HELMET = new Color(0.62f, 0.55f, 0.36f), SCRUB = new Color(0.25f, 0.28f, 0.26f);
    private static readonly Color[] BOXES = { FADED_RED, OCHRE, GRAY_TEAL, CREAM * 0.9f, new Color(0.33f, 0.29f, 0.29f) };
    // The fuel trucks of Sanctuary: cream tanks with a rust-red stripe, so the player knows them again in Stages 11 to 15.
    private static readonly Color TANK = new Color(0.55f, 0.53f, 0.47f), STRIPE = new Color(0.45f, 0.2f, 0.15f), CAB = new Color(0.34f, 0.38f, 0.36f);

    [MenuItem("The Last Mile/Art/Generate Industrial")]
    private static void Menu() => Debug.Log(Generate());

    /// <summary>All ten stages, or only one of them.</summary>
    public static string Generate(int onlyStage = 0)
    {
        var log = new StringBuilder();
        if (onlyStage <= 10) SectorArt.Generate(ROUTE, log, onlyStage).endlessStage = 6;
        if (onlyStage == 0 || onlyStage > 10)
        {
            BiomeData night = SectorArt.Generate(NIGHT, log, onlyStage);
            night.endlessStage = 11;
            night.locationName = "Industrial Corridor: Night";
        }
        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    // The canal, the tracks and the wires stay on their side of the road, and signs face the squad.
    private static bool CanTurn(int stage, int i) => false;

    private static Material Roadside(int stage)
    {
        switch (stage)
        {
            case 6: case 8: case 9: return Plain();
            case 10: case 13: return Scenery("Roadside_Fire", new Color(1.9f, 0.72f, 0.12f));
            default: return Scenery("Roadside_Lamps", new Color(1.45f, 0.92f, 0.38f));
        }
    }

    // The sun stands behind the squad. The lower it is, the straighter it shines up the road, so walls never darken a lane.
    private static BiomeLook Light(int stage)
    {
        switch (stage)
        {
            case 6: // Cold dawn.
                return Look(new Color(0.8f, 0.88f, 1f), 1.7f, new Vector3(28f, 344f, 0f), new Color(0.46f, 0.52f, 0.62f), new Color(0.47f, 0.56f, 0.66f), new Color(0.4f, 0.46f, 0.55f));
            case 7: // Pale sun through thin mist.
                return Look(new Color(1f, 0.89f, 0.72f), 2f, new Vector3(30f, 343f, 0f), new Color(0.5f, 0.52f, 0.56f), new Color(0.72f, 0.69f, 0.61f), new Color(0.55f, 0.5f, 0.4f));
            case 8: // Hard and clear, with the sea somewhere behind the stacks.
                return Look(new Color(1f, 0.98f, 0.93f), 2.6f, new Vector3(56f, 332f, 0f), new Color(0.4f, 0.45f, 0.52f), new Color(0.43f, 0.6f, 0.7f), new Color(0.45f, 0.48f, 0.5f));
            case 9: // Dust, and the first smoke.
                return Look(new Color(1f, 0.92f, 0.78f), 2f, new Vector3(42f, 336f, 0f), new Color(0.5f, 0.51f, 0.53f), new Color(0.57f, 0.53f, 0.46f), new Color(0.5f, 0.45f, 0.35f));
            case 10: // The sun behind black smoke. The road stays cool, for the Tanker's fire and the lane warnings.
                return Look(new Color(0.96f, 0.87f, 0.8f), 1.6f, new Vector3(40f, 337f, 0f), new Color(0.44f, 0.45f, 0.5f), new Color(0.24f, 0.215f, 0.21f), new Color(0.55f, 0.36f, 0.2f));
            case 11: // The last blue of the day.
                return Look(new Color(0.74f, 0.81f, 1f), 1.7f, new Vector3(34f, 341f, 0f), new Color(0.43f, 0.48f, 0.64f), new Color(0.2f, 0.27f, 0.43f), new Color(0.35f, 0.42f, 0.6f));
            case 12: // Clear moonlight.
                return Look(new Color(0.76f, 0.85f, 1f), 1.8f, new Vector3(46f, 334f, 0f), new Color(0.38f, 0.43f, 0.56f), new Color(0.075f, 0.105f, 0.19f), new Color(0.35f, 0.42f, 0.58f));
            case 13: // Deep teal, so the furnaces stand out.
                return Look(new Color(0.86f, 0.95f, 0.97f), 1.7f, new Vector3(44f, 336f, 0f), new Color(0.41f, 0.45f, 0.49f), new Color(0.05f, 0.13f, 0.145f), new Color(0.5f, 0.38f, 0.22f));
            case 14: // Floodlights.
                return Look(new Color(1f, 0.95f, 0.84f), 2f, new Vector3(52f, 332f, 0f), new Color(0.37f, 0.39f, 0.48f), new Color(0.055f, 0.06f, 0.125f), new Color(0.5f, 0.48f, 0.42f));
            default: // First light. Pale gold on the horizon, still cool on the road.
                return Look(new Color(0.9f, 0.9f, 1f), 1.8f, new Vector3(30f, 344f, 0f), new Color(0.48f, 0.49f, 0.58f), new Color(0.7f, 0.57f, 0.44f), new Color(0.6f, 0.48f, 0.34f));
        }
    }

    // Road
    #region
    private static MeshKit Ground(int stage)
    {
        var kit = new MeshKit(50 + stage) { Wear = 0f };
        switch (stage)
        {
            case 6: Slabs(kit, SLAB * 0.9f, 0.55f, 0.12f); break;
            case 8: Slabs(kit, SLAB * 0.74f, 0.66f, 0.08f); break;
            case 15: Slabs(kit, new Color(0.4f, 0.405f, 0.42f), 0.78f, 0f); break;
            case 7: Lanes(kit, ASPHALT * 0.95f, 0.98f, 1.05f, 24, 0.12f); break;
            case 9: Lanes(kit, new Color(0.31f, 0.315f, 0.33f), 0.88f, 1.05f, 24, 0.07f); break;
            case 10: Lanes(kit, new Color(0.27f, 0.285f, 0.315f), 0.95f, 1.04f, 24, 0.14f); break;
            case 11: Lanes(kit, new Color(0.31f, 0.325f, 0.36f), 0.96f, 1.04f, 24, 0.05f); break;
            case 12: Lanes(kit, new Color(0.32f, 0.33f, 0.36f), 0.96f, 1.05f, 24, 0.2f); break;
            case 13: Lanes(kit, new Color(0.31f, 0.32f, 0.33f), 0.95f, 1.04f, 24, 0.05f); break;
            default: Lanes(kit, new Color(0.3f, 0.285f, 0.285f), 0.87f, 1.04f, 32, 0f); break;
        }
        switch (stage)
        {
            case 6:
                for (int i = 0; i < 9; i++) Crack(kit, SLAB * 0.5f);
                break;
            case 7: // The old siding, filled in with asphalt. Only the tops of its rails still show.
                foreach (float x in new[] { -4.75f, -4.05f, 4.05f, 4.75f }) kit.Paint(STEEL * 0.95f).Panel(new Vector3(x, 0.006f, 0f), Vector3.up, 0.09f, 10f);
                for (int i = 0; i < 12; i++) Crack(kit, ASPHALT * 0.55f);
                break;
            case 8:
                Stains(kit, 14, 0.35f, 0.9f, SLAB * 0.68f);
                for (int i = 0; i < 10; i++) for (int side = -1; side <= 1; side += 2) kit.Paint(kit.Vary(CREAM, 0.1f)).Panel(new Vector3(side * 4.65f, 0.006f, i - 4.5f), Vector3.up, 0.6f, 0.035f);
                break;
            case 9:
                Stains(kit, 12, 0.3f, 0.9f, new Color(0.365f, 0.345f, 0.325f)); // Dust in the dips.
                for (int i = 0; i < 10; i++) Crack(kit, ASPHALT * 0.6f);
                break;
            case 10:
                Stains(kit, 16, 0.5f, 1.3f, new Color(0.215f, 0.225f, 0.25f));
                for (int i = 0; i < 8; i++) Crack(kit, SOOT);
                break;
            case 11: // Someone braked hard, more than once.
                for (int i = 0; i < 4; i++) Skid(kit, kit.Range(-3.6f, 3.6f), kit.Range(-4.6f, 2.2f));
                for (int i = 0; i < 6; i++) Crack(kit, ASPHALT * 0.55f);
                break;
            case 12:
                for (int i = 0; i < 16; i++) Crack(kit, ASPHALT * 0.55f);
                Stains(kit, 8, 0.3f, 0.7f, ASPHALT * 0.82f);
                break;
            case 13:
                Plates(kit, 9, new Color(0.37f, 0.38f, 0.39f));
                Stains(kit, 12, 0.3f, 0.9f, new Color(0.27f, 0.275f, 0.28f));
                break;
            case 14:
                Plates(kit, 7, new Color(0.27f, 0.275f, 0.29f));
                for (int i = 0; i < 50; i++) Flat(kit, kit.Range(-4.8f, 4.8f), kit.Range(-4.9f, 4.9f), kit.Range(0.06f, 0.16f), kit.Vary(i % 3 == 0 ? CLAY * 0.5f : CLAY * 0.7f, 0.12f));
                break;
            default:
                Stains(kit, 6, 0.5f, 1.1f, new Color(0.34f, 0.345f, 0.36f)); // Still wet.
                break;
        }
        return kit;
    }

    // Asphalt or dirt, in strips along the lanes: worn by the tires, and patched.
    private static void Lanes(MeshKit kit, Color road, float rut, float crown, int steps, float patched)
    {
        float[] across = { -5f, -4.6f, -3.55f, -3.05f, -1.95f, -1.45f, -0.35f, 0.35f, 1.45f, 1.95f, 3.05f, 3.55f, 4.6f, 5f };
        float[] shade = { 0.8f, crown, rut, crown, rut, crown, 0.95f, crown, rut, crown, rut, crown, 0.8f };
        for (int i = 0; i < across.Length - 1; i++)
        {
            for (int step = 0; step < steps; step++)
            {
                float from = step * 10f / steps - 5f, to = (step + 1) * 10f / steps - 5f;
                Color tone = road * (shade[i] * kit.Range(0.95f, 1.05f));
                if (kit.Range(0f, 1f) < patched) tone = road * kit.Range(0.76f, 0.88f);
                kit.Paint(tone).Patch(Vector3.up, new Vector3(across[i], 0f, from), new Vector3(across[i], 0f, to), new Vector3(across[i + 1], 0f, to), new Vector3(across[i + 1], 0f, from));
            }
        }
    }

    // Poured concrete, 5 meters to a slab, with tar in the joints.
    private static void Slabs(MeshKit kit, Color color, float joint, float replaced)
    {
        float[] across = { -5f, -2.5f, 0f, 2.5f, 5f };
        const int ROWS = 10;
        for (int i = 0; i < across.Length - 1; i++)
        {
            for (int row = 0; row < ROWS; row++)
            {
                Color slab = color * kit.Range(0.94f, 1.05f) * (kit.Range(0f, 1f) < replaced ? 0.84f : 1f);
                // Two halves with a slightly different tone, so a slab is not a flat tile.
                for (int half = 0; half < 2; half++)
                {
                    float left = Mathf.Lerp(across[i], across[i + 1], half * 0.5f), right = Mathf.Lerp(across[i], across[i + 1], (half + 1) * 0.5f), from = row - 5f, to = from + 1f;
                    kit.Paint(slab * kit.Range(0.97f, 1.03f)).Patch(Vector3.up, new Vector3(left, 0f, from), new Vector3(left, 0f, to), new Vector3(right, 0f, to), new Vector3(right, 0f, from));
                }
                kit.Paint(color * joint).Panel(new Vector3((across[i] + across[i + 1]) * 0.5f, 0.005f, row - 5f + 0.01f), Vector3.up, 2.5f, 0.02f);
            }
            if (i > 0) kit.Paint(color * joint).Panel(new Vector3(across[i], 0.005f, 0f), Vector3.up, 0.09f, 10f);
        }
    }

    private static void Stains(MeshKit kit, int count, float small, float large, Color color)
    {
        // Each one is a few blots of nearly the same tone, or it would look like a hole.
        for (int i = 0; i < count; i++)
        {
            float x = kit.Range(-4f, 4f), z = kit.Range(-4.6f, 4.6f), radius = kit.Range(small, large);
            for (int blot = 0; blot < 3; blot++) Flat(kit, x + kit.Range(-0.7f, 0.7f) * radius, z + kit.Range(-0.7f, 0.7f) * radius / 5f, radius * kit.Range(0.4f, 1f), kit.Vary(color, 0.03f));
        }
    }

    // Steel sheets over the holes, each with a darker edge.
    private static void Plates(MeshKit kit, int count, Color steel)
    {
        for (int i = 0; i < count; i++)
        {
            float z = -4.5f + (i + 0.5f) * 9f / count, x = (i % 2 == 0 ? -1f : 1f) * kit.Range(1.5f, 3.4f), wide = kit.Range(1.6f, 2.6f), roll = kit.Range(-1f, 1f);
            kit.Paint(steel * 0.6f).Panel(new Vector3(x, 0.005f, z), Vector3.up, wide + 0.12f, 0.5f, roll);
            kit.Paint(kit.Vary(steel, 0.07f)).Panel(new Vector3(x, 0.008f, z), Vector3.up, wide, 0.47f, roll);
        }
    }

    // Two black tracks that swerve and stop. Z is squeezed, because the tile is stretched.
    private static void Skid(MeshKit kit, float x, float z)
    {
        float swerve = kit.Range(-1f, 1f);
        for (int track = -1; track <= 1; track += 2)
        {
            for (int part = 0; part < 6; part++)
            {
                float a = part / 6f, b = (part + 1) / 6f, left = x + track * 0.75f + swerve * a * a, right = x + track * 0.75f + swerve * b * b;
                kit.Paint(new Color(0.235f, 0.245f, 0.275f)).Patch(Vector3.up, new Vector3(left - 0.12f, 0.007f, z + a * 2.4f), new Vector3(right - 0.12f, 0.007f, z + b * 2.4f), new Vector3(right + 0.12f, 0.007f, z + b * 2.4f), new Vector3(left + 0.12f, 0.007f, z + a * 2.4f));
            }
        }
    }

    // Always there, because it shows where one lane ends.
    private static MeshKit Divider(int stage)
    {
        var kit = new MeshKit(80 + stage) { Wear = 0f };
        Color white = new Color(0.55f, 0.54f, 0.5f), yellow = new Color(0.52f, 0.42f, 0.2f);
        switch (stage)
        {
            case 8: Dashes(kit, yellow * 0.88f, 0.1f, true); break;
            case 10: Dashes(kit, white * 0.85f, 0.2f); break;
            case 12: Dashes(kit, yellow * 0.95f, 0.16f, true); break;
            case 14: // A rail laid down the middle by the crew, half buried.
                kit.Paint(new Color(0.2f, 0.18f, 0.18f)).Slab(0f, 0.01f, 0f, 0.3f, 0.06f, TILE);
                kit.Paint(new Color(0.55f, 0.54f, 0.52f)).Panel(new Vector3(0f, 0.05f, 0f), Vector3.up, 0.13f, TILE); // Worn bright.
                break;
            case 15: Dashes(kit, white * 1.05f, 0f); break; // Chalked by surveyors who never came back.
            default: Dashes(kit, white, stage == 9 ? 0.25f : 0.14f); break;
        }
        return kit;
    }
    #endregion

    // Roadside
    #region
    private static void Build(MeshKit kit, int stage, int side, int lot)
    {
        switch (stage)
        {
            case 6: ServiceRoad(kit, side, lot); break;
            case 7: FactoryGates(kit, side, lot); break;
            case 8: ContainerYard(kit, side, lot); break;
            case 9: RailYard(kit, side, lot); break;
            case 10: FuelDepot(kit, side, lot); break;
            case 11: AmbushRoad(kit, side, lot); break;
            case 12: DriversStop(kit, side, lot); break;
            case 13: Foundry(kit, side, lot); break;
            case 14: Scrapyard(kit, side, lot); break;
            default: BuildingSite(kit, side, lot); break;
        }
    }

    // Parallel to the road, front ahead.
    private static void Along(MeshKit kit, int side, float x, float y, float z, float yaw = 0f, float roll = 0f) => kit.At(new Vector3(side * x, y, z), new Vector3(0f, side * yaw, roll));

    // A sign beside the road, turned a little toward the squad.
    private static void Board(MeshKit kit, int side, float x, float z, string text, float wide, float high, float foot, Color board, Color ink, float letters)
    {
        kit.At(new Vector3(side * x, 0f, z), new Vector3(0f, side * 11f, 0f));
        Sign(kit, text, wide, high, foot, board, ink, letters);
        kit.At(Vector3.zero);
    }

    private static void FuelTruck(MeshKit kit, int side, float x, float z, float yaw, float fold, bool isTorn, float roll = 0f)
    {
        Along(kit, side, x, 0f, z, yaw, side * roll);
        TankTrailer(kit, TANK, STRIPE, 8.5f, isTorn);
        Vector3 hitch = kit.ToWorld(new Vector3(0f, 0f, 2f));
        kit.At(hitch, new Vector3(0f, side * (yaw + fold), 0f));
        TruckCab(kit, CAB);
        kit.At(Vector3.zero);
    }

    private static void Rubble(MeshKit kit, int side, float near, float far, float ground, int count, Color color)
    {
        kit.At(Vector3.zero);
        for (int i = 0; i < count; i++) kit.Paint(kit.Vary(color, 0.15f)).Slab(new Vector3(side * kit.Range(near, far), ground + 0.12f, kit.Range(-11.5f, 11.5f)), new Vector3(kit.Range(0.3f, 1f), kit.Range(0.2f, 0.45f), kit.Range(0.3f, 0.8f)), new Vector3(kit.Range(-14f, 14f), kit.Range(0f, 180f), kit.Range(-14f, 14f)));
    }

    // Stage 6: the back way in. Nobody has driven it since the fuel stopped.
    private static void ServiceRoad(MeshKit kit, int side, int lot)
    {
        bool isCanal = side < 0;
        float near = isCanal ? 21f : 15f;
        if (isCanal)
        {
            Color wall = SLAB * 0.85f;
            Terrain(kit, side, new[] { 4.88f, 6.4f, 8f, 9.2f, 12.6f, 13.8f, 18f, 30f, 50f }, new[] { 0.012f, 0.01f, 0.05f, -1.5f, -1.5f, 0.05f, 0f, -0.1f, -0.4f },
                new[] { GRAVEL, SLAB, wall * 0.8f, WATER, wall * 0.9f, WEED, WEED, WEED * 0.8f }, new[] { WEED, SLAB * 0.9f, wall * 0.7f, WATER * 1.25f, wall * 0.75f, GRAVEL, GRAVEL, WEED * 0.7f }, 0.35f);
            for (int i = 0; i < 4; i++) kit.Paint(CREAM * 0.9f).Slab(-7.4f, 0.4f, -9.4f + i * 6.25f, 0.16f, 0.8f, 0.16f);
            kit.Paint(STEEL * 0.8f).Slab(-7.4f, 0.75f, 0f, 0.08f, 0.1f, LENGTH);
            Pylon(kit, -16f, 0f, 10.5f, LENGTH);
        }
        else
        {
            Terrain(kit, side, new[] { 4.88f, 6.2f, 8.4f, 13f, 22f, 34f, 50f }, new[] { 0.012f, 0.01f, 0f, 0f, 0f, -0.1f, -0.4f },
                new[] { GRAVEL, WEED, GRAVEL, WEED, GRAVEL, WEED * 0.8f }, new[] { WEED, GRAVEL, WEED * 0.9f, GRAVEL * 0.9f, WEED, WEED * 0.7f }, 0.7f);
            ChainFence(kit, 8.4f, -HALF, HALF, 0f, 0.14f);
        }
        Tufts(kit, side, 5.3f, 7f, 0f, 7, 0.4f, WEED * 1.2f);

        switch (lot)
        {
            case 0:
                Stand(kit, side, near + 4f, 0f, 0f);
                Warehouse(kit, 18f, 4.6f, 8f, GRAY_TEAL, 3, 1);
                break;
            case 1: // The price of fuel, from when there was some.
                Board(kit, side, isCanal ? 15f : 10.6f, -5f, "FUEL", 3.6f, 1.7f, 3.6f, FADED_RED, PAPER, 1.1f);
                Board(kit, side, isCanal ? 15f : 10.6f, -5.1f, "NONE", 3.2f, 1.1f, 2.2f, PAPER * 0.8f, SPRAY, 0.75f);
                Stand(kit, side, near + 3f, 0f, 5f);
                Block(kit, 9f, 3.2f, 5f, PLASTER, FADED_RED);
                Window(kit, new Vector3(-2f, 1.5f, 2.5f), Vector3.forward, 3f, 1.5f, 2);
                Door(kit, new Vector3(2.4f, 0f, 2.5f), Vector3.forward, STEEL * 0.6f, 1, true);
                break;
            case 2:
                Stand(kit, side, near + 4.5f, 0f, 3f, 4f);
                Warehouse(kit, 14f, 5f, 9f, OCHRE * 0.95f, 2, -1);
                Along(kit, side, near - 2.2f, 0f, 0f, 6f);
                Trailer(kit, CREAM * 0.9f, 8f, false);
                break;
            case 3: // Pipes for a drain nobody finished.
                Stand(kit, side, near, 0f, 3f, 5f);
                PipeStack(kit, 0.85f, 5f, SLAB * 1.05f);
                Stand(kit, side, near + 1f, 0f, -6f, -12f);
                PipeStack(kit, 0.6f, 4f, SLAB);
                Trees(kit, side, near + 5f, near + 14f, 0f, 3, WEED, 0.7f);
                break;
            case 4:
                for (int i = 0; i < 2; i++)
                {
                    Stand(kit, side, near + 3f, 0f, -4.5f + i * 8f);
                    StorageTank(kit, 3f, 5.5f, i == 0 ? CREAM * 0.85f : GRAY_TEAL, false);
                }
                break;
            case 5: // The pump house.
                Stand(kit, side, near + 1f, 0f, -2f);
                Block(kit, 6f, 3.4f, 5f, BRICK, SLAB * 0.8f);
                Door(kit, new Vector3(-1.4f, 0f, 2.5f), Vector3.forward, GRAY_TEAL * 0.8f, 0, true);
                Panes(kit, new Vector3(1.4f, 1.9f, 2.5f), Vector3.forward, 1.8f, 1f, 3, 0f);
                for (int i = 0; i < 2; i++) kit.Paint(RUST * 1.2f).Bone(new Vector3(-2f + i * 0.9f, 0.5f, 2.4f), new Vector3(-2f + i * 0.9f, 0.5f, 6f), 0.24f, 0.24f, 6);
                Stand(kit, side, near + 1f, 0f, 7.5f, 70f);
                Car(kit, CARS[1], 0, true);
                break;
            case 6:
                Board(kit, side, isCanal ? 15.5f : 11f, 4f, "DEPOT", 6f, 2.1f, 3f, new Color(0.24f, 0.33f, 0.32f), PAPER, 1.25f);
                Trees(kit, side, near, near + 12f, 0f, 4, WEED, 0.6f);
                Stand(kit, side, near, 0f, -8f, 30f);
                Car(kit, CARS[4], 2);
                break;
            default:
                Trees(kit, side, near - 1f, near + 13f, 0f, 5, WEED, 0.55f);
                for (int i = 0; i < 4; i++) Bush(kit, new Vector3(side * kit.Range(near - 2f, near + 5f), 0f, kit.Range(-11f, 11f)), kit.Range(0.6f, 1.1f), WEED);
                Rubble(kit, side, near - 1f, near + 6f, 0f, 6, SLAB);
                break;
        }
    }

    // Stage 7: the lights are still on, because nobody was left to switch them off.
    private static void FactoryGates(MeshKit kit, int side, int lot)
    {
        const float G = 0.1f, LIT = 0.55f;
        Terrain(kit, side, new[] { 4.88f, 7.4f, 7.6f, 12f, 22f, 34f, 50f }, new[] { 0f, 0.05f, G, G, G, 0f, -0.3f },
            new[] { SLAB * 0.9f, GRAVEL, SLAB * 0.8f, GRAVEL * 0.9f, GRAVEL * 0.8f, WEED * 0.8f }, new[] { SLAB * 0.9f, SLAB * 0.85f, GRAVEL * 0.9f, SLAB * 0.8f, WEED, WEED * 0.7f }, 0.4f);
        Sidewalk(kit, side, 7.5f, SLAB);
        if (side < 0) PowerPole(kit, -8.2f, G, LENGTH);

        switch (lot)
        {
            case 0:
            case 4:
                Stand(kit, side, 17f, G, 0f);
                SawtoothHall(kit, 22f, 5.2f, 9f, 4, lot == 0 ? BRICK : PLASTER * 0.9f, LIT, lot == 0 ? 0.6f : 0f);
                ChainFence(kit, side * 9.2f, -HALF, HALF, G, 0.12f);
                break;
            case 1: // The bus stop. The whole shift waited here.
                Stand(kit, side, 9f, G, 2f);
                kit.Paint(STEEL * 0.7f).Slab(0f, 2.5f, 0f, 5f, 0.12f, 1.9f);
                for (int i = -1; i <= 1; i += 2) kit.Slab(i * 2.3f, 1.25f, -0.7f, 0.12f, 2.5f, 0.12f).Slab(i * 2.3f, 1.25f, 0.7f, 0.12f, 2.5f, 0.12f);
                kit.Paint(GLASS * 1.8f).Slab(0f, 1.4f, -0.8f, 4.4f, 1.6f, 0.06f);
                kit.Paint(PLANK).Slab(0f, 0.5f, -0.4f, 3.6f, 0.1f, 0.5f);
                kit.Paint(HELMET, 0.35f).Panel(new Vector3(0f, 2.42f, 0f), Vector3.down, 3f, 0.3f);
                Dropped(kit, side, G, 9);
                Stand(kit, side, 18f, G, -1f);
                SawtoothHall(kit, 20f, 4.8f, 7f, 4, BRICK * 0.95f, LIT);
                break;
            case 2: // Employees only.
                for (int i = 0; i < 5; i++)
                {
                    kit.At(Vector3.zero).Paint(PAPER * 0.85f).Panel(new Vector3(side * 12.6f, G + 0.06f, i * 4.2f - 10.5f), Vector3.up, 5f, 0.14f);
                    if (i == 2) continue;
                    Stand(kit, side, 12.6f + kit.Range(-0.3f, 0.3f), G, i * 4.2f - 8.4f, i % 2 * 180f + kit.Range(-4f, 4f));
                    Car(kit, CARS[(i * 2) % CARS.Length], 0, i == 3);
                }
                Stand(kit, side, 21f, G, 0f);
                Block(kit, 20f, 4.4f, 5f, PLASTER, BRICK);
                for (int i = 0; i < 4; i++) Panes(kit, new Vector3(-7.2f + i * 4.8f, 2.6f, 2.5f), Vector3.forward, 3.4f, 1.3f, 4, LIT);
                break;
            case 3: // The gate itself: booth, barrier, and the clock everyone punched.
                Stand(kit, side, 9.6f, G, -5f);
                Booth(kit, PLASTER, LIT);
                kit.Paint(PAPER * 0.8f).Slab(new Vector3(4.6f, 1.6f, 0.4f), new Vector3(6.4f, 0.16f, 0.16f), new Vector3(0f, 0f, 14f));
                Board(kit, side, 10f, 4f, "SHIFT 3", 5.4f, 1.6f, 2.6f, BRICK * 0.8f, PAPER, 0.95f);
                Dropped(kit, side, G, 6);
                Stand(kit, side, 20f, G, 2f);
                SawtoothHall(kit, 18f, 5f, 7f, 3, BRICK, LIT, 1f);
                break;
            case 5:
                Stand(kit, side, 16f, G, 3f);
                Block(kit, 14f, 6f, 7f, BRICK * 0.9f, SLAB * 0.8f);
                for (int row = 0; row < 2; row++) for (int i = 0; i < 4; i++) Panes(kit, new Vector3(-5f + i * 3.35f, 1.7f + row * 2.6f, 3.5f), Vector3.forward, 2.2f, 1.4f, 3, LIT);
                Stand(kit, side, 17f, G, -8f);
                Chimney(kit, 1.5f, 11f, BRICK);
                break;
            case 6:
                Stand(kit, side, 14f, G, -5f);
                StorageTank(kit, 2.4f, 6f, CREAM * 0.8f, false);
                Stand(kit, side, 15f, G, 4f, 90f);
                Trailer(kit, GRAY_TEAL, 8f, false);
                Stand(kit, side, 22f, G, 1f);
                Warehouse(kit, 20f, 5f, 6f, OCHRE * 0.9f, 3, 2);
                ChainFence(kit, side * 9.2f, -HALF, HALF, G, 0.3f);
                break;
            default:
                Stand(kit, side, 13.5f, G, -2f);
                Block(kit, 12f, 3.4f, 6f, PLASTER * 0.95f, GRAY_TEAL);
                for (int i = 0; i < 3; i++) Panes(kit, new Vector3(-3.8f + i * 2.8f, 1.8f, 3f), Vector3.forward, 2f, 1.3f, 3, LIT);
                Door(kit, new Vector3(4.6f, 0f, 3f), Vector3.forward, FADED_RED, 0, true);
                Text(kit, "CANTEEN", new Vector3(-0.6f, 3.05f, 3.05f), Vector3.forward, 0.55f, PAPER, 0.05f);
                Dropped(kit, side, G, 5);
                Stand(kit, side, 10f, G, 8.5f, 80f);
                Car(kit, CARS[2], 1);
                break;
        }
    }

    // Lunch boxes, helmets and bags, let go of all at once.
    private static void Dropped(MeshKit kit, int side, float ground, int count)
    {
        kit.At(Vector3.zero);
        for (int i = 0; i < count; i++)
        {
            var at = new Vector3(side * kit.Range(5.7f, 9f), ground + 0.04f, kit.Range(-9f, 9f));
            if (i % 3 == 0) Helmet(kit, at, HELMET);
            else if (i % 3 == 1) kit.Paint(kit.Vary(GRAY_TEAL * 1.2f, 0.15f)).Brick(at + Vector3.up * 0.13f, new Vector3(0.42f, 0.26f, 0.26f), 0.05f, new Vector3(0f, kit.Range(0f, 180f), 0f));
            else Suitcase(kit, at, FADED_RED * 0.9f, kit.Range(0f, 180f), i % 2 == 0);
        }
    }

    // Stage 8: walls of steel, and no way to see around the next one.
    private static void ContainerYard(MeshKit kit, int side, int lot)
    {
        const float G = 0.03f;
        Color yard = SLAB * 0.74f;
        Terrain(kit, side, new[] { 4.88f, 7f, 11f, 17f, 26f, 38f, 50f }, new[] { 0f, 0.01f, G, G, G, 0f, -0.2f },
            new[] { yard, yard * 0.95f, yard, yard * 0.9f, yard * 0.9f, yard * 0.85f }, new[] { yard * 0.92f, yard * 1.05f, yard * 0.9f, yard, yard * 0.8f, yard * 0.8f }, 0.3f);
        for (int i = 0; i < 3; i++) kit.Paint(yard * 0.6f).Spot(new Vector3(side * kit.Range(6f, 9f), G + 0.05f + i * 0.004f, kit.Range(-11f, 11f)), kit.Range(0.4f, 1f));
        for (int i = 0; i < 2; i++) Text(kit, "ABCDEFGH"[lot] + (i == 0 ? "1" : "2"), new Vector3(side * 6.2f, G + 0.02f, -6f + i * 12f), Vector3.up, 1.3f, CREAM * 0.9f);

        Color Pick5(int i) => BOXES[(lot * 2 + i) % BOXES.Length];
        kit.At(Vector3.zero);
        switch (lot)
        {
            case 0:
            case 3: // A wall two high, three deep in places.
                for (int i = 0; i < 3; i++)
                {
                    float z = -8.1f + i * 7f;
                    Container(kit, new Vector3(side * 10f, G, z), Pick5(i), i == 1 && lot == 3 ? 1 : 0, 90f);
                    if (i != 1 || lot == 0) Container(kit, new Vector3(side * 10.1f, G + 2.6f, z + kit.Range(-0.3f, 0.3f)), Pick5(i + 2), 0, 90f + kit.Range(-3f, 3f));
                    Container(kit, new Vector3(side * 14.2f, G, z), Pick5(i + 1), 0, 90f);
                    Container(kit, new Vector3(side * 14.2f, G + 2.6f, z), Pick5(i + 4), 0, 90f);
                }
                break;
            case 1: // One slid off and burst.
                Container(kit, new Vector3(side * 13f, G, -7f), Pick5(0), 0, 90f);
                Container(kit, new Vector3(side * 13f, G + 2.6f, -7f), Pick5(1), 0, 90f);
                kit.At(new Vector3(side * 9.6f, G + 0.2f, 1.5f), new Vector3(0f, side * 62f, 24f));
                Container(kit, Vector3.zero, Pick5(2), 1);
                kit.At(Vector3.zero);
                Container(kit, new Vector3(side * 13.6f, G, 6.5f), Pick5(3), 0, 90f);
                Rubble(kit, side, 6.6f, 9f, G, 7, PLANK);
                Container(kit, new Vector3(side * 18f, G, 1f), Pick5(4), 0, 90f);
                break;
            case 2:
                Stand(kit, side, 14.5f, G, -3f);
                ReachStacker(kit, OCHRE * 1.05f);
                Container(kit.At(Vector3.zero), new Vector3(side * 10.4f, G, 7.5f), Pick5(1), 0, 90f);
                Container(kit, new Vector3(side * 14f, G, 8f), Pick5(2), 0, 90f);
                Container(kit, new Vector3(side * 14f, G + 2.6f, 8f), Pick5(3), 0, 90f);
                Container(kit, new Vector3(side * 20f, G, -4f), Pick5(4), 0, 90f);
                break;
            case 4: // A lane into the yard, seen from its end.
                for (int i = 0; i < 4; i++)
                {
                    float z = -10f + i * 6.4f;
                    Container(kit, new Vector3(side * 12f, G, z), Pick5(i), i == 2 ? 1 : 0, side < 0 ? 180f : 0f);
                    if (i % 2 == 0) Container(kit, new Vector3(side * 12.4f, G + 2.6f, z), Pick5(i + 3));
                }
                Stand(kit, side, 8.4f, G, -6.6f, 200f);
                Forklift(kit, OCHRE, 0.5f);
                break;
            case 5: // The office on stilts.
                Stand(kit, side, 13f, G, 2f);
                for (int i = 0; i < 4; i++) kit.Paint(STEEL * 0.6f).Slab(i % 2 * 5f - 2.5f, 1.3f, i / 2 * 2f - 1f, 0.22f, 2.6f, 0.22f);
                Container(kit, new Vector3(0f, 2.6f, 0f), CREAM * 0.85f);
                Panes(kit, new Vector3(-0.8f, 4.1f, 1.26f), Vector3.forward, 3.4f, 1.1f, 4, 0f);
                for (int i = 0; i < 7; i++) kit.Paint(STEEL * 0.7f).Slab(3.4f + i * 0.4f, 2.5f - i * 0.37f, 0.8f, 0.42f, 0.07f, 1f);
                Container(kit.At(Vector3.zero), new Vector3(side * 13f, G, -8f), Pick5(2), 0, 90f);
                Container(kit, new Vector3(side * 17.5f, G, 6f), Pick5(3), 0, 90f);
                Container(kit, new Vector3(side * 17.5f, G + 2.6f, 6f), Pick5(1), 0, 90f);
                Stand(kit, side, 8.6f, G, 8f, 40f);
                Forklift(kit, FADED_RED, 1.6f);
                break;
            case 6: // Someone lived here for a while.
                Container(kit, new Vector3(side * 11f, G, -4f), Pick5(0), 0, 90f);
                Stand(kit, side, 11f, G, -4f);
                kit.Paint(PAPER).Slab(new Vector3(0f, 1.5f, 1.32f), new Vector3(4.4f, 1.5f, 0.05f), new Vector3(0f, 0f, 2f));
                Text(kit, "TOO MANY", new Vector3(0f, 1.5f, 1.36f), Vector3.forward, 0.6f, SPRAY);
                Container(kit.At(Vector3.zero), new Vector3(side * 11.3f, G, 4.4f), Pick5(3), 1, 90f + side * 90f);
                Container(kit, new Vector3(side * 16f, G, 0f), Pick5(1), 0, 90f);
                Container(kit, new Vector3(side * 16f, G + 2.6f, 0f), Pick5(4), 0, 90f);
                for (int i = 0; i < 4; i++) Drum(kit, new Vector3(side * kit.Range(7.6f, 9f), G, 8f + i * 0.8f), i % 2 == 0 ? GRAY_TEAL : RUST, i == 3);
                break;
            default:
                Along(kit, side, 10f, G, 6f, 4f);
                kit.Paint(STEEL * 0.4f).Slab(0f, 1.05f, -5f, 2.4f, 0.24f, 11f);
                Container(kit, new Vector3(0f, 1.18f, -6f), Pick5(0), 0, 90f);
                Along(kit, side, 10.2f, G, 8f, 9f);
                TruckCab(kit, FADED_RED);
                Container(kit.At(Vector3.zero), new Vector3(side * 15f, G, -7f), Pick5(1), 0, 90f);
                Container(kit, new Vector3(side * 15f, G, 0f), Pick5(2), 0, 90f);
                Container(kit, new Vector3(side * 15f, G + 2.6f, -4f), Pick5(3), 0, 90f);
                break;
        }
    }

    // Stage 9: the last trains out, and the scales that stopped every truck.
    private static void RailYard(MeshKit kit, int side, int lot)
    {
        const float G = 0f;
        Color bed = GRAVEL * 0.92f;
        Terrain(kit, side, new[] { 4.88f, 6.4f, 8.6f, 13.4f, 20f, 32f, 50f }, new[] { 0.012f, 0.01f, G, G, G, -0.1f, -0.3f },
            new[] { GRAVEL, CLAY, bed, bed, WEED, CLAY * 0.9f }, new[] { CLAY, GRAVEL, bed * 0.9f, bed * 0.85f, CLAY, WEED * 0.8f }, 0.4f);
        if (side < 0)
        {
            Track(kit, -11f, G, LENGTH);
            Track(kit, -16f, G, LENGTH);
        }
        Tufts(kit, side, 5.4f, 8f, 0f, 7, 0.4f, DRY);

        if (side < 0)
        {
            // Trains stand along the tracks. Wagon length is 10 meters, so two fit a piece.
            switch (lot)
            {
                case 0:
                    Wagon(kit, 11f, -6f, 0); Wagon(kit, 11f, 5f, 1); Wagon(kit, 16f, 0f, 2);
                    break;
                case 1: // Off the rails.
                    kit.At(new Vector3(-10.4f, 0.75f, -4f), new Vector3(0f, 104f, 58f)); TankWagon(kit, GRAY_TEAL);
                    kit.At(new Vector3(-12.6f, 0.1f, 6.4f), new Vector3(0f, 72f, 6f)); Boxcar(kit, FADED_RED, true);
                    kit.At(Vector3.zero).Paint(CINDER).Spot(new Vector3(-8.4f, 0.03f, -4f), 1.6f);
                    Rubble(kit, side, 7.4f, 9.6f, G, 6, WOOD);
                    break;
                case 2:
                    Wagon(kit, 11f, 2f, 1); Wagon(kit, 16f, -6f, 0); Wagon(kit, 16f, 5f, 0);
                    Signal(kit, -8.6f, -8f);
                    break;
                case 3:
                    Wagon(kit, 16f, -5f, 2); Wagon(kit, 16f, 6f, 1);
                    Stand(kit, side, 10.8f, G, 0f); Sandbags(kit, 5f, 4);
                    for (int i = 0; i < 3; i++) Drum(kit.At(Vector3.zero), new Vector3(-8.4f, G, 5f + i * 0.8f), i == 1 ? FADED_RED : GRAY_TEAL, i == 2);
                    break;
                case 4:
                    Wagon(kit, 11f, -5.6f, 0); Wagon(kit, 11f, 4.8f, 0);
                    Stand(kit, side, 23f, 0f, 0f); StorageTank(kit, 3.6f, 6f, CREAM * 0.8f, false);
                    break;
                case 5: // Platform and the sign of a station nobody waits at.
                    Wagon(kit, 11f, 4f, 2);
                    kit.At(Vector3.zero).Paint(SLAB).Slab(-20f, 0.5f, 0f, 4f, 1f, 22f);
                    Stand(kit, side, 20.5f, 1f, 0f); Block(kit, 12f, 3f, 3f, BRICK, PLASTER * 0.8f);
                    Panes(kit, new Vector3(-2f, 1.6f, 1.5f), Vector3.forward, 4f, 1.1f, 5, 0f);
                    Signal(kit, -8.6f, -9f);
                    break;
                case 6:
                    Wagon(kit, 11f, -5f, 1); Wagon(kit, 16f, -4f, 0); Wagon(kit, 16f, 7f, 2);
                    break;
                default:
                    Wagon(kit, 16f, 1f, 0); Signal(kit, -8.6f, 2f);
                    Stand(kit, side, 9.4f, G, -6f, 30f); Car(kit, CARS[3], 2, true);
                    break;
            }
            return;
        }

        switch (lot)
        {
            case 0: // The scales.
                kit.At(Vector3.zero).Paint(STEEL * 0.75f).Slab(9.5f, 0.12f, 0f, 3.6f, 0.24f, 15f);
                for (int i = 0; i < 2; i++) kit.Paint(OCHRE * 0.9f).Slab(9.5f + (i * 2 - 1) * 1.95f, 0.3f, 0f, 0.16f, 0.5f, 15f);
                Along(kit, side, 9.5f, 0.24f, 5f); Trailer(kit, OCHRE * 0.85f, 9f, true);
                Stand(kit, side, 14.6f, G, 0f); Booth(kit, PLASTER, 0f, true);
                Board(kit, side, 13f, -8f, "SCALES", 5f, 1.5f, 2.6f, GRAY_TEAL * 0.8f, PAPER, 0.9f);
                break;
            case 1: // A checkpoint that Heavies walked through.
                kit.At(new Vector3(8.4f, G, -2f)); Sandbags(kit, 4.4f, 4);
                kit.At(new Vector3(9.6f, G, 5f), new Vector3(0f, 24f, 0f)); Sandbags(kit, 3.8f, 3);
                Stand(kit, side, 13f, G, 1f, 12f, 7f); Booth(kit, GRAY_TEAL, 0f, true);
                Board(kit, side, 10f, -8f, "STOP", 3.2f, 1.5f, 1.7f, FADED_RED, PAPER, 0.95f);
                Stand(kit, side, 17f, G, 8f, 70f); Car(kit, CARS[0], 2);
                break;
            case 2:
            case 6: // Tanks behind the fence: the depot is close.
                ChainFence(kit, 9f, -HALF, HALF, G, 0.2f);
                Stand(kit, side, 18f, G, lot == 2 ? -6f : 4f); StorageTank(kit, 4.2f, 6.4f, lot == 2 ? CREAM * 0.8f : GRAY_TEAL, false);
                Stand(kit, side, 14f, G, lot == 2 ? 6f : -8f); StorageTank(kit, 2.2f, 4.4f, RUST * 1.2f, false);
                break;
            case 3:
                Along(kit, side, 10.4f, G, 7f, -7f); TruckCab(kit, GRAY_TEAL);
                Along(kit, side, 10.2f, G, 4.6f, -3f); Trailer(kit, CREAM * 0.85f, 10f, true);
                Stand(kit, side, 19f, G, 0f); Warehouse(kit, 18f, 4.6f, 7f, OCHRE * 0.85f, 3, 0);
                break;
            case 4:
                Stand(kit, side, 13f, G, -3f, 4f); PipeStack(kit, 0.75f, 6f, RUST * 0.95f);
                Stand(kit, side, 14f, G, 6f, -6f);
                for (int row = 0; row < 3; row++) for (int i = 0; i < 5; i++) kit.Paint(kit.Vary(WOOD, 0.2f)).Slab(0f, 0.15f + row * 0.3f, -1.2f + i * 0.6f, 4.8f, 0.24f, 0.34f);
                Trees(kit, side, 19f, 30f, 0f, 3, DRY, 0.8f);
                break;
            case 5:
                Stand(kit, side, 18f, G, 0f); Warehouse(kit, 20f, 5f, 8f, FADED_RED, 4, 2);
                Rubble(kit, side, 7f, 12f, G, 8, WOOD);
                break;
            default:
                Trees(kit, side, 10f, 26f, 0f, 5, DRY, 0.75f);
                Stand(kit, side, 10f, G, -6f, 40f); Car(kit, CARS[2], 1);
                Rubble(kit, side, 7f, 13f, G, 6, SLAB);
                break;
        }
    }

    private static void Wagon(MeshKit kit, float x, float z, int kind)
    {
        kit.At(new Vector3(-x, 0.2f, z), new Vector3(0f, 90f, 0f));
        if (kind == 2) Boxcar(kit, z > 0f ? BRICK : OCHRE * 0.85f, z > 0f);
        else TankWagon(kit, kind == 0 ? new Color(0.24f, 0.24f, 0.26f) : CREAM * 0.8f);
        kit.At(Vector3.zero);
    }

    private static void Signal(MeshKit kit, float x, float z)
    {
        kit.At(new Vector3(x, 0f, z));
        kit.Paint(STEEL * 0.6f).Bone(Vector3.zero, Vector3.up * 5f, 0.1f, 0.08f, 5);
        kit.Paint(DARK * 1.6f).Slab(0f, 4.6f, -0.1f, 0.5f, 1.3f, 0.3f);
        for (int i = 0; i < 3; i++) kit.Paint(GLASS * 2f).Panel(new Vector3(0f, 5f - i * 0.4f, -0.27f), Vector3.back, 0.26f, 0.26f, 45f);
        kit.At(Vector3.zero);
    }

    // Stage 10: the depot. Everything here either burns or has burned.
    private static void FuelDepot(MeshKit kit, int side, int lot)
    {
        const float G = 0f;
        Color ash = new Color(0.24f, 0.225f, 0.215f), dirt = new Color(0.3f, 0.27f, 0.25f);
        Terrain(kit, side, new[] { 4.88f, 6.4f, 9f, 14f, 22f, 34f, 50f }, new[] { 0.012f, 0.01f, G, G, G, -0.1f, -0.3f },
            new[] { dirt, ash, dirt, ash, dirt * 0.9f, ash * 0.8f }, new[] { ash, dirt, ash * 0.8f, ash * 0.7f, ash * 0.8f, ash * 0.7f }, 0.6f);
        // Pipes run the whole route on the right, low enough to see the tanks over them.
        if (side > 0) PipeRack(kit, 8.8f, G, 2.5f, new[] { CREAM * 0.8f, RUST * 0.85f, GRAY_TEAL }, LENGTH);
        float near = side > 0 ? 15.5f : 13f;
        kit.At(Vector3.zero);
        for (int i = 0; i < 3; i++) kit.Paint(ash * 0.72f).Spot(new Vector3(side * kit.Range(6.4f, 12f), 0.05f + i * 0.004f, kit.Range(-10f, 10f)), kit.Range(0.8f, 1.8f));

        switch (lot)
        {
            case 0: // This one split.
                Stand(kit, side, near + 3.4f, G, 0f); StorageTank(kit, 4.6f, 7f, CREAM * 0.7f, true);
                kit.At(Vector3.zero);
                for (int i = 0; i < 3; i++) Flames(kit, new Vector3(side * (near + 3.4f + kit.Range(-2.6f, 2.6f)), 5.4f, kit.Range(-2.6f, 2.6f)), 1.7f, 4);
                kit.Lamplight(new Vector3(side * (near - 2.4f), 0.07f, 1f), 2.75f, 0.15f);
                break;
            case 1:
            case 5:
                for (int i = 0; i < 2; i++) { Stand(kit, side, near + 2.6f, G, -6f + i * 11f); StorageTank(kit, 3.5f, 5.8f, i == lot % 2 ? GRAY_TEAL * 0.9f : CREAM * 0.72f, false); }
                if (lot == 1) Flames(kit.At(Vector3.zero), new Vector3(side * (near + 6.5f), 0f, 0.5f), 1.6f, 5);
                if (lot == 5) { Along(kit, side, near - 2f, G, 4f, 8f); Trailer(kit, SOOT * 1.4f, 7f, true); }
                break;
            case 2: // Foam everywhere, and it was not enough.
                Along(kit, side, near + 0.5f, G, 4f, -14f); TruckCab(kit, FADED_RED);
                Along(kit, side, near + 0.9f, G, 1.8f, -14f); TankTrailer(kit, FADED_RED * 0.95f, PAPER, 6f, false);
                kit.At(Vector3.zero);
                for (int i = 0; i < 9; i++) kit.Paint(kit.Vary(PAPER * 1.05f, 0.06f)).Lathe(new Vector3(side * kit.Range(near - 3f, near + 5f), 0f, kit.Range(-9f, 8f)), Vector3.zero, new Vector3(1f, 0.35f, 0.8f), 7, false, new Vector2(1.1f, 0f), new Vector2(0.8f, 0.7f), new Vector2(0.25f, 1f));
                break;
            case 3: // The filling racks, where the trucks stood in line.
                Stand(kit, side, near + 2f, G, 0f);
                for (int i = -1; i <= 1; i++) kit.Paint(STEEL * 0.55f).Slab(i * 7f, 2.3f, -1.6f, 0.3f, 4.6f, 0.3f).Slab(i * 7f, 2.3f, 1.8f, 0.3f, 4.6f, 0.3f);
                kit.Paint(SOOT * 1.8f).Slab(new Vector3(0f, 4.75f, 0f), new Vector3(16f, 0.3f, 5f), new Vector3(3f, 0f, -2f));
                for (int i = 0; i < 3; i++) kit.Paint(i == 1 ? SOOT * 1.5f : FADED_RED).Slab(-4.5f + i * 4.5f, 1f, 0f, 0.9f, 2f, 0.7f);
                Along(kit, side, near + 6f, G, 6f); TankTrailer(kit, SOOT * 1.6f, SOOT, 8f, true);
                Flames(kit.At(Vector3.zero), new Vector3(side * (near + 5.4f), 2.6f, 1f), 1.2f);
                break;
            case 4:
                Stand(kit, side, near + 5f, G, 3f); StorageTank(kit, 4.4f, 6.6f, CREAM * 0.65f, true);
                Flames(kit.At(Vector3.zero), new Vector3(side * (near + 5f), 5.2f, 3f), 2.2f, 5);
                Stand(kit, side, near, G, -8f); Booth(kit, SOOT * 2f, 0f, true);
                break;
            case 6:
                Board(kit, side, near - 1.6f, 3f, "NO FLAMES", 7f, 1.7f, 2.4f, OCHRE * 0.85f, SOOT, 0.95f);
                for (int i = 0; i < 7; i++) Drum(kit, new Vector3(side * (near + kit.Range(-1f, 3f)), G, -9f + i * 1.1f), i % 3 == 0 ? SOOT * 1.8f : i % 3 == 1 ? RUST * 1.2f : GRAY_TEAL, i % 3 == 2);
                Stand(kit, side, near + 7f, G, 0f); StorageTank(kit, 3.6f, 5.4f, GRAY_TEAL * 0.85f, true);
                Flames(kit.At(Vector3.zero), new Vector3(side * (near + 7f), 4.2f, 0f), 2f, 5);
                break;
            default: // Burned out cars that came for the last liters.
                for (int i = 0; i < 3; i++) { Stand(kit, side, near + kit.Range(-0.6f, 1.6f), G, -8f + i * 6.4f, kit.Range(-50f, 50f)); Car(kit, CARS[i], 2, i == 1); }
                Flames(kit.At(Vector3.zero), new Vector3(side * (near + 1f), 0.8f, -1.8f), 0.9f, 4);
                kit.Lamplight(new Vector3(side * (near - 1.4f), 0.07f, -1.8f), 2.25f, 0.18f);
                Trees(kit, side, near + 6f, near + 16f, 0f, 3, dirt, 1f);
                break;
        }
    }

    // Stage 11: our own trucks. Taken apart, not torn apart.
    private static void AmbushRoad(MeshKit kit, int side, int lot)
    {
        const float G = -0.05f;
        Color verge = new Color(0.29f, 0.3f, 0.28f), field = new Color(0.27f, 0.29f, 0.24f);
        Terrain(kit, side, new[] { 4.88f, 6.2f, 8.2f, 13f, 21f, 33f, 50f }, new[] { 0.012f, 0.01f, G, G, -0.1f, -0.3f, -0.6f },
            new[] { GRAVEL * 0.85f, verge, field, verge, field, field * 0.8f }, new[] { verge, field, verge * 1.1f, field, verge * 0.9f, field * 0.7f }, 0.9f);
        ChainFence(kit, side * 8.2f, -HALF, HALF, G, 0.35f);
        Tufts(kit, side, 5.4f, 7.8f, 0f, 8, 0.45f, WEED);

        switch (lot)
        {
            case 0:
                FuelTruck(kit, side, 12f, 3f, 12f, -26f, true);
                Hoses(kit, side, 10f, -3f);
                break;
            case 1: // One headlight still on.
                FuelTruck(kit, side, 12.4f, -1f, 168f, 14f, false);
                kit.Paint(PAPER, 0.8f).Panel(new Vector3(side * 13.4f, 0.98f, -6.3f), Vector3.back, 0.42f, 0.32f);
                kit.Lamplight(new Vector3(side * 12.2f, 0.02f, -9.4f), 2.38f, 0.21f);
                break;
            case 2: // On its side, and drained.
                Along(kit, side, 12.6f, 1.1f, 6f, 30f, side * 88f); TankTrailer(kit, TANK, STRIPE, 8.5f, true);
                kit.At(Vector3.zero).Paint(SOOT).Spot(new Vector3(side * 9.6f, 0.02f, 0f), 2.2f);
                Trees(kit, side, 17f, 28f, -0.1f, 3, field, 0.8f);
                break;
            case 3: // Wheels off, wheels stacked. Somebody took their time.
                Along(kit, side, 12f, -0.35f, 5f, -5f); TruckCab(kit, CAB);
                kit.At(Vector3.zero);
                for (int stack = 0; stack < 2; stack++) for (int i = 0; i < 4 - stack; i++) kit.Paint(TIRE * 1.5f).Lathe(new Vector3(side * (9.7f + stack * 0.2f), G + 0.18f + i * 0.34f, -2f + stack * 1.4f), Vector3.zero, Vector3.one, 8, false, new Vector2(0.52f, -0.16f), new Vector2(0.52f, 0.16f));
                Trees(kit, side, 16f, 28f, -0.1f, 4, field, 0.6f);
                break;
            case 4: // The trap: a trunk, and tracks where it was dragged off again.
                kit.At(Vector3.zero).Paint(WOOD * 0.8f).Bone(new Vector3(side * 7f, 0.4f, -5f), new Vector3(side * 13f, 0.5f, 1.5f), 0.42f, 0.3f, 7);
                for (int i = 0; i < 2; i++) kit.Paint(CLAY * 0.6f).Patch(Vector3.up, new Vector3(side * 5f, 0.03f, -7f + i * 1.6f), new Vector3(side * 5f, 0.03f, -6.5f + i * 1.6f), new Vector3(side * 10f, 0.03f, -2f + i * 1.6f), new Vector3(side * 10f, 0.03f, -2.5f + i * 1.6f));
                Trees(kit, side, 13f, 27f, -0.1f, 5, field, 0.5f);
                break;
            case 5:
                FuelTruck(kit, side, 11.6f, 5f, -4f, 0f, false);
                Stand(kit, side, 11.6f, 0f, 0f);
                Mark(kit, new Vector3(0f, 2.4f, 1.45f), Vector3.forward, 1.9f);
                break;
            case 6:
                Board(kit, side, 10.6f, 0f, "TRUCKS", 5f, 1.5f, 2.4f, new Color(0.24f, 0.31f, 0.33f), PAPER, 0.9f);
                Stand(kit, side, 12f, G, 7f, 24f); Car(kit, CARS[4], 1, true);
                Trees(kit, side, 14f, 28f, -0.1f, 4, field, 0.6f);
                break;
            default: // A lookout, with the lamp still warm.
                Stand(kit, side, 13f, G, 0f);
                for (int i = 0; i < 4; i++) kit.Paint(WOOD).Slab(i % 2 * 2.2f - 1.1f, 1.9f, i / 2 * 2.2f - 1.1f, 0.18f, 3.8f, 0.18f);
                kit.Paint(PLANK * 0.8f).Slab(0f, 3.5f, 0f, 2.8f, 0.16f, 2.8f).Slab(0f, 4.1f, 1.35f, 2.8f, 0.9f, 0.1f);
                kit.Paint(FADED_RED * 0.8f).Slab(new Vector3(0f, 5.5f, 0f), new Vector3(3.2f, 0.12f, 3.2f), new Vector3(9f, 0f, 0f));
                for (int i = 0; i < 2; i++) kit.Paint(WOOD).Slab(i * 2.2f - 1.1f, 4.6f, -1.1f, 0.14f, 1.9f, 0.14f).Slab(i * 2.2f - 1.1f, 4.6f, 1.1f, 0.14f, 1.9f, 0.14f);
                kit.Paint(PAPER, 0.85f).Slab(0.7f, 4.75f, 1.35f, 0.26f, 0.36f, 0.26f);
                Trees(kit, side, 17f, 29f, -0.1f, 4, field, 0.6f);
                break;
        }
    }

    private static void Hoses(MeshKit kit, int side, float x, float z)
    {
        kit.At(Vector3.zero);
        Vector3 at = new Vector3(side * x, 0.1f, z);
        for (int i = 0; i < 6; i++)
        {
            Vector3 next = at + new Vector3(side * kit.Range(-0.9f, 0.5f), 0f, kit.Range(0.6f, 1.1f));
            kit.Paint(DARK * 1.8f).Bone(at, next, 0.1f, 0.1f, 5);
            at = next;
        }
        for (int i = 0; i < 4; i++) Drum(kit, new Vector3(side * (x - 0.6f - i % 2 * 0.8f), 0f, z - 1.4f - i * 0.6f), i % 2 == 0 ? GRAY_TEAL : FADED_RED, i == 3);
    }

    // Stage 12: where the drivers stopped driving, and what they wrote down.
    private static void DriversStop(MeshKit kit, int side, int lot)
    {
        const float G = 0f;
        Color lotGround = new Color(0.33f, 0.33f, 0.34f), gravel = new Color(0.37f, 0.37f, 0.38f);
        Terrain(kit, side, new[] { 4.88f, 6.6f, 9f, 15f, 24f, 35f, 50f }, new[] { 0.012f, 0.01f, G, G, G, -0.1f, -0.4f },
            new[] { gravel, lotGround, gravel, lotGround, gravel * 0.8f, SCRUB }, new[] { gravel * 0.9f, gravel, lotGround, gravel * 0.9f, SCRUB, SCRUB * 0.8f }, 0.4f);
        Litter(kit, side, 5.6f, 10f, 0.02f, 5);

        switch (lot)
        {
            case 0: // Rigs in a row, all with their backs to the yard.
            case 3:
                for (int i = 0; i < 2; i++)
                {
                    kit.At(new Vector3(side * (11f + i * 4.6f), G, 2.6f + i * 1.4f), new Vector3(0f, side * 4f, 0f)); Trailer(kit, i == 0 ? CREAM * 0.9f : GRAY_TEAL, 9f, false);
                    if (i == 0) Text(kit, lot == 0 ? "HARD HAT" : "TURN BACK", new Vector3(side * -1.34f, 2.55f, -4.5f), Vector3.right * -side, 0.95f, SPRAY);
                    kit.At(kit.ToWorld(new Vector3(0f, 0f, 2f)), new Vector3(0f, side * 4f, 0f)); TruckCab(kit, CARS[(lot + i * 2) % CARS.Length]);
                }
                break;
            case 1: // The diner. One light on, nobody in.
                Stand(kit, side, 14f, G, 1f);
                Block(kit, 14f, 3.4f, 6f, PLASTER * 0.95f, FADED_RED);
                Panes(kit, new Vector3(-2.4f, 1.7f, 3f), Vector3.forward, 7f, 1.5f, 6, 0.6f);
                Door(kit, new Vector3(4f, 0f, 3f), Vector3.forward, STEEL * 0.7f, 0, true);
                kit.Paint(FADED_RED * 0.9f).Slab(new Vector3(-0.6f, 2.8f, 3.7f), new Vector3(11f, 0.12f, 1.5f), new Vector3(13f, 0f, 0f));
                Text(kit, "DINER", new Vector3(-1f, 4.7f, 3f), Vector3.forward, 1.3f, PAPER, 0.06f);
                kit.At(Vector3.zero).Lamplight(new Vector3(side * 9f, 0.04f, 0f), 3.0f, 0.15f);
                Stand(kit, side, 9.4f, G, -8.6f, 20f); Car(kit, CARS[4], 0, true);
                break;
            case 2: // Helmets on poles. A border.
                for (int i = 0; i < 5; i++) { kit.At(new Vector3(side * (8.2f + i % 2 * 0.9f), G, -8.5f + i * 4.2f)); HelmetPole(kit, 2.1f + i % 3 * 0.35f, HELMET); }
                Stand(kit, side, 14f, G, 0f, 8f); Trailer(kit, FADED_RED, 8f, true);
                Trees(kit, side, 18f, 30f, 0f, 3, SCRUB, 0.7f);
                break;
            case 4:
                Stand(kit, side, 13f, G, 0f);
                for (int i = 0; i < 2; i++) kit.Paint(PAPER * 0.7f).Slab(i * 6f - 3f, 2.3f, 0f, 0.35f, 4.6f, 0.35f);
                kit.Paint(STEEL * 0.8f).Slab(0f, 4.75f, 0f, 11f, 0.5f, 5f);
                kit.Paint(HELMET, 0.5f).Panel(new Vector3(0f, 4.6f, 2.52f), Vector3.forward, 9f, 0.16f);
                for (int i = 0; i < 2; i++) kit.Paint(GRAY_TEAL).Brick(new Vector3(i * 6f - 3f, 0.95f, 1f), new Vector3(0.8f, 1.7f, 0.6f), 0.06f);
                kit.At(Vector3.zero).Lamplight(new Vector3(side * 11f, 0.04f, 0f), 3.75f, 0.105f);
                Along(kit, side, 13.4f, G, 7.5f, 84f); TruckCab(kit, CARS[2]);
                break;
            case 5: // They slept in their cabs and lit fires in drums.
                kit.At(Vector3.zero);
                Drum(kit, new Vector3(side * 10.4f, G, 0f), RUST);
                Flames(kit, new Vector3(side * 10.4f, 0.85f, 0f), 0.42f, 4);
                kit.Lamplight(new Vector3(side * 10.4f, 0.04f, 0f), 2.75f, 0.18f);
                for (int i = 0; i < 4; i++) kit.Paint(kit.Vary(PLANK, 0.15f)).Slab(new Vector3(side * 10.4f + Mathf.Cos(i * 1.6f) * 1.8f, 0.25f, Mathf.Sin(i * 1.6f) * 1.8f), new Vector3(0.6f, 0.5f, 0.5f), new Vector3(0f, i * 50f, 0f));
                Along(kit, side, 15f, G, 5f, 20f); Trailer(kit, OCHRE * 0.9f, 8f, false);
                Along(kit, side, 13f, G, -7f, 70f); TruckCab(kit, GRAY_TEAL);
                break;
            case 6:
                Board(kit, side, 10f, 3f, "TURN BACK", 7.4f, 1.9f, 2.5f, PAPER * 0.8f, SPRAY, 1f);
                Stand(kit, side, 12f, G, -6f, 40f); Car(kit, CARS[1], 1, true);
                Trees(kit, side, 16f, 30f, 0f, 4, SCRUB, 0.6f);
                break;
            default:
                Trees(kit, side, 11f, 28f, 0f, 5, SCRUB, 0.6f);
                kit.At(new Vector3(side * 8.4f, G, -4f)); HelmetPole(kit, 2.3f, HELMET);
                PipeStack(kit.At(new Vector3(side * 12f, G, 5f), new Vector3(0f, 80f, 0f)), 0.7f, 4f, SLAB * 0.9f);
                break;
        }
    }

    // Stage 13: the furnaces run again, in shifts.
    private static void Foundry(MeshKit kit, int side, int lot)
    {
        const float G = 0f, HEAT = 0.75f;
        Color slag = new Color(0.25f, 0.245f, 0.25f), plate = new Color(0.33f, 0.34f, 0.35f);
        Terrain(kit, side, new[] { 4.88f, 6.6f, 9.4f, 15f, 24f, 35f, 50f }, new[] { 0.012f, 0.01f, G, G, G, -0.1f, -0.3f },
            new[] { CINDER * 1.3f, plate, slag, CINDER, slag, CINDER }, new[] { slag, slag, CINDER * 1.2f, slag * 0.9f, CINDER, CINDER * 0.8f }, 0.4f);
        kit.At(Vector3.zero).Paint(STEEL * 0.7f).Slab(side * 6.5f, 0.12f, 0f, 0.14f, 0.24f, LENGTH);

        switch (lot)
        {
            case 0:
            case 4: // The hall, with its doors open on the furnace.
                Stand(kit, side, 18f, G, 0f);
                SawtoothHall(kit, 22f, 5.6f, 9f, 4, lot == 0 ? BRICK * 0.85f : PLASTER * 0.65f, 0.4f, 1f);
                Mouth(kit, new Vector3(2.75f, 0f, 4.62f), 3.6f, 3.6f, HEAT);
                kit.At(Vector3.zero).Lamplight(new Vector3(side * 11.4f, 0.05f, side * 2.75f), 3.5f, 0.24f);
                break;
            case 1: // Ladles, one still full.
                for (int i = 0; i < 3; i++)
                {
                    kit.At(new Vector3(side * 12f, G, -6f + i * 5.5f));
                    kit.Paint(STEEL * 0.5f).Lathe(new Vector3(0f, 0.25f, 0f), Vector3.zero, Vector3.one, 9, false, new Vector2(0.95f, 0f), new Vector2(1.3f, 1.9f), new Vector2(1.36f, 2.1f));
                    kit.Paint(i == 1 ? PAPER : SOOT, i == 1 ? HEAT : 0f).Spot(new Vector3(0f, 2.38f, 0f), 1.05f);
                    kit.Paint(STEEL * 0.65f).Slab(0f, 1.5f, 0f, 3.2f, 0.25f, 0.25f);
                }
                Stand(kit, side, 21f, G, 0f); SawtoothHall(kit, 18f, 5f, 6f, 3, BRICK * 0.8f, 0.4f);
                break;
            case 2:
            case 6: // Slag, still warm inside.
                kit.At(Vector3.zero);
                Heap(kit, new Vector3(side * 13.5f, 0f, -5f), 4f, 3f, slag * 0.9f, 0.4f);
                Heap(kit, new Vector3(side * 14.5f, 0f, 4.5f), 4.6f, 3.8f, CINDER * 1.2f, lot == 2 ? 0.5f : 0f);
                Heap(kit, new Vector3(side * 21f, 0f, 0f), 5f, 4.4f, slag * 0.8f);
                if (lot == 6) { Stand(kit, side, 9.2f, G, 9f, 70f); Forklift(kit, OCHRE * 0.9f, 0.3f); }
                break;
            case 3: // They count their shifts on the wall.
                Stand(kit, side, 13f, G, 0f);
                kit.Paint(PLASTER * 0.75f).Slab(0f, 1.9f, 0f, 17f, 3.8f, 0.5f);
                kit.Paint(SLAB * 0.6f).Slab(0f, 3.9f, 0f, 17.2f, 0.25f, 0.7f);
                for (int row = 0; row < 2; row++) for (int group = 0; group < 6; group++)
                {
                    float x = -6.6f + group * 2.6f, y = 2.7f - row * 1.4f;
                    if (row == 1 && group > 3) break;
                    for (int i = 0; i < 4; i++) kit.Paint(PAPER).Panel(new Vector3(x + i * 0.38f, y, 0.28f), Vector3.forward, 0.12f, 1f, kit.Range(-4f, 4f));
                    kit.Paint(PAPER).Panel(new Vector3(x + 0.57f, y, 0.3f), Vector3.forward, 0.12f, 1.9f, 62f);
                }
                Stand(kit, side, 19f, G, -6f); Chimney(kit, 1.6f, 11f, BRICK * 0.8f);
                Stand(kit, side, 20f, G, 5f); Chimney(kit, 1.4f, 10f, BRICK * 0.75f);
                break;
            case 5:
                Stand(kit, side, 15f, G, 2f);
                Block(kit, 12f, 6f, 7f, PLASTER * 0.6f, STEEL * 0.6f);
                for (int i = 0; i < 3; i++) Mouth(kit, new Vector3(-4f + i * 4f, 0.6f, 3.52f), 1.9f, 1.7f, i == 1 ? 0f : HEAT);
                for (int i = 0; i < 3; i++) kit.Paint(RUST).Bone(new Vector3(-4f + i * 4f, 6f, 0f), new Vector3(-4f + i * 4f, 8.6f, 0f), 0.5f, 0.42f, 7);
                kit.At(Vector3.zero).Lamplight(new Vector3(side * 10f, 0.05f, 2f), 2.75f, 0.195f);
                break;
            default: // Lockers and helmets, lined up for the next shift.
                Stand(kit, side, 11f, G, -3f);
                for (int i = 0; i < 8; i++)
                {
                    kit.Paint(kit.Vary(GRAY_TEAL * 0.85f, 0.08f)).Slab(-3.5f + i, 1f, 0f, 0.94f, 2f, 0.6f);
                    if (i % 3 != 1) Helmet(kit, new Vector3(-3.5f + i, 2f, 0f), HELMET);
                }
                Stand(kit, side, 17f, G, 3f); PipeStack(kit, 0.6f, 5f, RUST * 1.1f);
                Stand(kit, side, 22f, G, -3f); Warehouse(kit, 16f, 5f, 6f, STEEL * 0.6f, 3, -1);
                break;
        }
    }

    // An opening with fire behind it: hot at the bottom, darker toward the top.
    private static void Mouth(MeshKit kit, Vector3 foot, float wide, float high, float heat)
    {
        kit.Paint(STEEL * 0.35f).Panel(foot + new Vector3(0f, high * 0.5f, 0.02f), Vector3.forward, wide + 0.5f, high + 0.3f);
        for (int i = 0; i < 4; i++) kit.Paint(heat > 0f ? OCHRE * (1f - i * 0.18f) : DARK, heat * (1f - i * 0.27f)).Panel(foot + new Vector3(0f, high * (i + 0.5f) / 4f, 0.05f), Vector3.forward, wide, high / 4f);
    }

    // Stage 14: the crew built walls out of what we left behind.
    private static void Scrapyard(MeshKit kit, int side, int lot)
    {
        const float G = 0f;
        Color dirt = CLAY * 0.78f, dark = new Color(0.23f, 0.215f, 0.215f);
        Terrain(kit, side, new[] { 4.88f, 6.4f, 9f, 14f, 23f, 34f, 50f }, new[] { 0.012f, 0.01f, G, G, G, -0.1f, -0.3f },
            new[] { dirt, dark, dirt, dark, dark, dark * 0.8f }, new[] { dark, dirt * 0.9f, dark, dirt * 0.8f, dark * 0.8f, dark * 0.7f }, 0.7f);
        if (lot % 2 == 0)
        {
            Stand(kit, side, 7.4f, G, 0f, -side * 45f); FloodMast(kit, 7.6f, 0.95f);
            kit.At(Vector3.zero).Lamplight(new Vector3(side * 7.6f, 0.05f, -1f), 3.25f, 0.3f);
        }

        Color Wreck(int i) => Color.Lerp(CARS[(lot + i * 3) % CARS.Length], RUST, 0.35f) * 0.8f;
        switch (lot)
        {
            case 0:
            case 5: // Pressed and stacked, higher than a truck.
                for (int i = 0; i < 5; i++)
                {
                    kit.At(Vector3.zero);
                    for (int row = 0; row < 5 - i % 2; row++) CrushedCar(kit, new Vector3(side * (11.5f + kit.Range(-0.2f, 0.2f)), row * 0.66f, -9.6f + i * 4.7f), Wreck(i + row), kit.Range(-5f, 5f));
                    if (i % 2 == 0) for (int row = 0; row < 4; row++) CrushedCar(kit, new Vector3(side * (15f + kit.Range(-0.2f, 0.2f)), row * 0.66f, -9f + i * 4.7f), Wreck(i + row + 1), kit.Range(-9f, 9f));
                }
                break;
            case 1: // The magnet, still holding one.
                kit.At(new Vector3(side * 17f, G, 5f), new Vector3(0f, 90f, 0f)); MagnetCrane(kit, OCHRE * 0.95f, 9f, 3.4f);
                CrushedCar(kit, new Vector3(7.95f, 3.5f, -0.3f), Wreck(1), 70f);
                Heap(kit.At(Vector3.zero), new Vector3(side * 13f, 0f, -6f), 4f, 2.4f, RUST * 0.75f);
                Scraps(kit, side, 10f, 16f, 10);
                break;
            case 2: // A barricade of theirs. Spikes toward us.
                Barricade(kit, side, 9.6f, -3f, 6f);
                for (int row = 0; row < 4; row++) CrushedCar(kit.At(Vector3.zero), new Vector3(side * 13.5f, row * 0.66f, 6f), Wreck(row), kit.Range(-6f, 6f));
                for (int row = 0; row < 3; row++) CrushedCar(kit, new Vector3(side * 17f, row * 0.66f, -2f), Wreck(row + 2), 90f + kit.Range(-6f, 6f));
                break;
            case 3:
                kit.At(Vector3.zero);
                Heap(kit, new Vector3(side * 14f, 0f, 0f), 5.4f, 3.6f, new Color(0.26f, 0.2f, 0.17f));
                Heap(kit, new Vector3(side * 12f, 0f, 8f), 3f, 1.8f, STEEL * 0.6f);
                Scraps(kit, side, 9f, 17f, 16);
                break;
            case 4: // The press.
                Stand(kit, side, 14f, G, 0f);
                kit.Paint(OCHRE * 0.85f).Slab(0f, 0.6f, 0f, 7f, 1.2f, 3.4f);
                for (int i = 0; i < 4; i++) kit.Paint(STEEL * 0.6f).Slab(i % 2 * 6f - 3f, 2.6f, i / 2 * 2.8f - 1.4f, 0.4f, 4.4f, 0.4f);
                kit.Paint(OCHRE * 0.8f).Slab(0f, 4.2f, 0f, 7f, 1.1f, 3.4f);
                CrushedCar(kit, new Vector3(0f, 1.2f, 0f), Wreck(2), 90f);
                for (int row = 0; row < 3; row++) CrushedCar(kit.At(Vector3.zero), new Vector3(side * 11.4f, row * 0.66f, 8.4f), Wreck(row), kit.Range(-6f, 6f));
                break;
            case 6:
                for (int i = 0; i < 3; i++) { Stand(kit, side, 11.6f + i % 2 * 1.4f, G, -8f + i * 7f, 90f + kit.Range(-25f, 25f)); Car(kit, Wreck(i), 2); }
                Stand(kit, side, 19f, G, 0f); Warehouse(kit, 18f, 5f, 7f, RUST * 1.1f, 3, 1);
                break;
            default: // Tires, a throne of them.
                kit.At(Vector3.zero);
                for (int i = 0; i < 6; i++) for (int row = 0; row < 3 + i % 3; row++) kit.Paint(kit.Vary(TIRE * 1.7f, 0.15f)).Lathe(new Vector3(side * (10.5f + i / 3 * 1.5f + kit.Range(-0.1f, 0.1f)), 0.18f + row * 0.36f, -3f + i % 3 * 1.6f), Vector3.zero, Vector3.one, 8, false, new Vector2(0.62f, -0.17f), new Vector2(0.62f, 0.17f));
                Barricade(kit, side, 10f, 6.5f, 5f);
                Heap(kit.At(Vector3.zero), new Vector3(side * 18f, 0f, -3f), 5f, 3f, RUST * 0.7f);
                break;
        }
    }

    private static void Scraps(MeshKit kit, int side, float near, float far, int count)
    {
        kit.At(Vector3.zero);
        for (int i = 0; i < count; i++)
        {
            var at = new Vector3(side * kit.Range(near, far), kit.Range(0.2f, 1.6f), kit.Range(-9f, 9f));
            var turn = new Vector3(kit.Range(-60f, 60f), kit.Range(0f, 180f), kit.Range(-60f, 60f));
            kit.Paint(kit.Vary(i % 3 == 0 ? RUST * 1.3f : i % 3 == 1 ? STEEL * 0.8f : BOXES[i % BOXES.Length], 0.12f)).Slab(at, i % 2 == 0 ? new Vector3(1.6f, 0.07f, 1f) : new Vector3(0.16f, 0.16f, 2.4f), turn);
        }
    }

    // Sheet metal and girders, bolted together by hands that remember how.
    private static void Barricade(MeshKit kit, int side, float x, float z, float wide)
    {
        kit.At(new Vector3(side * x, 0f, z), new Vector3(0f, side * -18f, 0f));
        int sheets = Mathf.RoundToInt(wide / 1.1f);
        for (int i = 0; i < sheets; i++)
        {
            float at = (i + 0.5f) * wide / sheets - wide * 0.5f, high = kit.Range(1.8f, 2.7f);
            kit.Paint(kit.Vary(i % 2 == 0 ? RUST * 0.85f : STEEL * 0.6f, 0.12f)).Slab(new Vector3(at, high * 0.5f, kit.Range(-0.06f, 0.06f)), new Vector3(1.15f, high, 0.1f), new Vector3(0f, 0f, kit.Range(-6f, 6f)));
        }
        foreach (float y in new[] { 0.7f, 1.6f }) kit.Paint(STEEL * 0.5f).Slab(new Vector3(0f, y, -0.14f), new Vector3(wide * 1.04f, 0.18f, 0.14f), new Vector3(0f, 0f, kit.Range(-3f, 3f)));
        for (int i = 0; i < sheets; i++)
        {
            float at = (i + 0.5f) * wide / sheets - wide * 0.5f;
            kit.Paint(STEEL * 0.75f).Bone(new Vector3(at, 0.15f, 0.3f), new Vector3(at + kit.Range(-0.2f, 0.2f), 1.25f, -1.3f), 0.07f, 0.015f, 4);
        }
        kit.At(Vector3.zero);
    }

    // Stage 15: he is building something. Out of our trucks, our steel, and his crew.
    private static void BuildingSite(MeshKit kit, int side, int lot)
    {
        const float G = 0f;
        Color earth = new Color(0.36f, 0.33f, 0.31f), fresh = new Color(0.45f, 0.45f, 0.46f);
        Terrain(kit, side, new[] { 4.88f, 6.6f, 9f, 15f, 24f, 35f, 50f }, new[] { 0.012f, 0.01f, G, G, G, -0.1f, -0.3f },
            new[] { fresh * 0.85f, earth, earth, earth * 0.9f, earth * 0.85f, earth * 0.75f }, new[] { fresh * 0.8f, GRAVEL * 0.9f, earth * 0.85f, GRAVEL * 0.8f, earth * 0.75f, earth * 0.7f }, 0.7f);

        // The overpass follows the road on the left, and stops wherever he ran out of steel.
        bool hasDeck = side < 0 && lot != 2 && lot != 5;
        if (side < 0)
        {
            kit.At(Vector3.zero);
            foreach (float z in new[] { -6.25f, 6.25f })
            {
                kit.Paint(fresh * 0.92f).Brick(new Vector3(-14f, 2.6f, z), new Vector3(1.7f, 5.2f, 1.3f), 0.12f, default, 0.9f, 0.9f).Slab(-14f, 5.4f, z, 5.6f, 0.7f, 1.5f);
                if (!hasDeck) Rebar(kit, new Vector3(-14f, 5.7f, z), 4.8f, 1f, 1.5f, 9);
            }
            if (hasDeck)
            {
                kit.Paint(fresh).Slab(-14f, 6f, 0f, 6.4f, 0.55f, LENGTH);
                kit.Paint(fresh * 0.88f).Slab(-11f, 6.6f, 0f, 0.3f, 0.7f, LENGTH).Slab(-17f, 6.6f, 0f, 0.3f, 0.7f, LENGTH);
                for (int i = 0; i < 6; i++) kit.Paint(fresh * 0.7f).Panel(new Vector3(-10.79f, 6f, -10.4f + i * 4.17f), Vector3.right, 0.1f, 0.55f);
            }
        }

        switch (lot)
        {
            case 0:
                if (side < 0) { Stand(kit, side, 11f, G, 0f); Scaffold(kit, 5, 2); }
                else { Stand(kit, side, 13f, G, 0f); Skeleton(kit, fresh, 3); }
                break;
            case 1: // Our trucks, parked in a row as if they were his.
            case 6:
                for (int i = 0; i < 2; i++) FuelTruck(kit, side, side < 0 ? 9.2f + i * 11f : 10f + i * 4.4f, 3f - i * 1.5f, 0f, 0f, i == 1);
                break;
            case 2:
                Along(kit, side, 10f, G, 2f, 10f); MixerTruck(kit, OCHRE * 0.9f, PLASTER);
                Heap(kit.At(Vector3.zero), new Vector3(side * 12f, 0f, -8f), 3f, 1.8f, GRAVEL * 1.05f);
                break;
            case 3:
                if (side > 0) { Stand(kit, side, 14.5f, G, 0f); Skeleton(kit, fresh, 2); Stand(kit, side, 10.5f, G, 0f); Scaffold(kit, 4, 2); }
                else for (int i = 0; i < 4; i++) { kit.At(new Vector3(side * 9.4f, G, -7f + i * 3.6f)); HelmetPole(kit, 2.4f, HELMET); }
                break;
            case 4: // Work lamps, burning since midnight.
                Stand(kit, side, 8.6f, G, -4f, -side * 45f); FloodMast(kit, 5.5f, 0.95f);
                kit.At(Vector3.zero).Lamplight(new Vector3(side * 8f, 0.05f, -4f), 2.5f, 0.135f);
                Stand(kit, side, 10f, G, 5f, 6f); PipeStack(kit, 0.65f, 4.6f, fresh);
                if (side > 0) { Stand(kit, side, 17f, G, -3f); Skeleton(kit, fresh, 2); }
                break;
            case 5: // Rebar cages and timber.
                kit.At(Vector3.zero);
                for (int row = 0; row < 3; row++) for (int i = 0; i < 4; i++) kit.Paint(kit.Vary(PLANK, 0.12f)).Slab(side * (9.2f + i * 0.5f), 0.15f + row * 0.28f, -5f, 0.44f, 0.24f, 5f);
                Rebar(kit, new Vector3(side * 11f, 0f, 5f), 2.6f, 2.6f, 2.8f, 22);
                kit.Paint(fresh * 0.9f).Slab(side * 11f, 0.25f, 5f, 3.4f, 0.5f, 3.4f);
                if (side > 0) { kit.At(new Vector3(19f, G, 2f), new Vector3(0f, 90f, 0f)); MagnetCrane(kit, FADED_RED, 10f, 4.5f); }
                break;
            default:
                Barricade(kit, side, 9f, -4f, 5f);
                Stand(kit, side, side < 0 ? 9.6f : 13f, G, 5f); Booth(kit, OCHRE * 0.85f, 0.6f);
                if (side > 0) { kit.At(Vector3.zero); Heap(kit, new Vector3(20f, 0f, -4f), 5f, 3f, earth * 0.9f); }
                break;
        }
    }

    // A building that is only floors and columns so far.
    private static void Skeleton(MeshKit kit, Color color, int floors)
    {
        const float WIDE = 13f, DEEP = 5f, HIGH = 2.8f;
        for (int floor = 0; floor < floors; floor++)
        {
            bool isLast = floor == floors - 1;
            for (int i = 0; i < 4; i++) for (int row = -1; row <= 1; row += 2) kit.Paint(kit.Vary(color * 0.88f, 0.04f)).Slab(-WIDE * 0.5f + 0.4f + i * (WIDE - 0.8f) / 3f, floor * HIGH + HIGH * 0.5f, row * (DEEP * 0.5f - 0.3f), 0.45f, HIGH, 0.45f);
            float wide = isLast ? WIDE * 0.62f : WIDE;
            kit.Paint(color).Slab((wide - WIDE) * 0.5f, (floor + 1) * HIGH, 0f, wide, 0.3f, DEEP);
            if (isLast) Rebar(kit, new Vector3((wide - WIDE) * 0.5f, (floor + 1) * HIGH, 0f), wide * 0.9f, DEEP * 0.8f, 1.2f, 10);
        }
    }
    #endregion
}
