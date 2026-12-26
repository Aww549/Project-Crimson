using UnityEngine;

/// <summary>
/// Sanctuary's own vehicles, one for every boss arc. All of them are old, patched and driven hard. Front toward +Z, and the
/// back is dark and covered, so the squad can climb in and be gone.
/// </summary>
public static partial class SceneryKit
{
    private static readonly Color MUD = new Color(0.25f, 0.2f, 0.15f), HEADLAMP = new Color(1f, 0.86f, 0.6f);

    /// <summary>The camp's old pickup, with a canvas cover over its bed.</summary>
    public static void CampPickup(MeshKit kit)
    {
        Color paint = new Color(0.3f, 0.38f, 0.41f), cover = new Color(0.46f, 0.41f, 0.31f);
        // Frame, hood and cab
        kit.Paint(STEEL * 0.35f).Slab(0f, 0.6f, 0f, 1.5f, 0.24f, 5.6f);
        kit.Paint(paint).Box(new Vector3(0f, 1.05f, 2.05f), new Vector3(2f, 0.72f, 1.7f), 0.14f, default, 0.94f, 0.96f);
        kit.Paint(RUST).Panel(new Vector3(-0.35f, 1.425f, 2.1f), Vector3.up, 0.8f, 0.9f, 12f); // A hood that was welded.
        kit.Paint(paint * 0.95f).Slab(0f, 1.05f, 0.65f, 2.1f, 0.74f, 1.5f);
        kit.Paint(GLASS).Brick(new Vector3(0f, 1.74f, 0.55f), new Vector3(1.9f, 0.68f, 1.45f), 0.02f, default, 0.86f, 0.76f);
        kit.Paint(paint * 1.08f).Brick(new Vector3(0f, 2.11f, 0.5f), new Vector3(1.72f, 0.1f, 1.2f), 0.03f);
        kit.Paint(FADED_RED).Panel(new Vector3(1.065f, 1.08f, 0.65f), Vector3.right, 1.15f, 0.66f); // A door from another truck.

        // Bull bar and lamps
        kit.Paint(STEEL * 0.55f).Slab(0f, 0.72f, 3.02f, 2.1f, 0.26f, 0.16f).Slab(0f, 1.22f, 3.08f, 1.7f, 0.09f, 0.09f);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(STEEL * 0.55f).Slab(side * 0.6f, 1f, 3.06f, 0.09f, 0.6f, 0.09f);
            kit.Paint(HEADLAMP, 0.9f).Panel(new Vector3(side * 0.74f, 1.12f, 2.93f), Vector3.forward, 0.32f, 0.24f);
            kit.Paint(paint * 0.6f).Slab(side * 1.02f, 1.02f, 1.95f, 0.16f, 0.2f, 1.25f).Slab(side * 1.02f, 1.02f, -1.75f, 0.16f, 0.2f, 1.25f);
            foreach (float z in new[] { 1.95f, -1.75f }) Wheel(kit, side * 0.96f, z, 0.46f);
            kit.Paint(MUD).Panel(new Vector3(side * 1.055f, 0.82f, 0.3f), Vector3.right * side, 1.9f, 0.26f);
        }

        // Bed, hoops and canvas
        kit.Paint(paint * 0.9f);
        for (int side = -1; side <= 1; side += 2) kit.Slab(side * 1f, 1.05f, -1.5f, 0.1f, 0.62f, 2.8f);
        kit.Paint(DARK * 1.4f).Slab(0f, 0.8f, -1.5f, 1.95f, 0.1f, 2.8f);
        kit.Paint(DARK).Patch(Vector3.back, new Vector3(-0.95f, 0.85f, -0.3f), new Vector3(-0.93f, 2.05f, -0.3f), new Vector3(-0.4f, 2.4f, -0.3f), new Vector3(0.4f, 2.4f, -0.3f), new Vector3(0.93f, 2.05f, -0.3f), new Vector3(0.95f, 0.85f, -0.3f));
        const int BAYS = 4;
        float Sag(int i) => i % 2 == 1 ? 0.1f : 0f;
        for (int i = 0; i < BAYS; i++)
        {
            float a = -0.12f - 2.72f * i / BAYS, b = -0.12f - 2.72f * (i + 1) / BAYS;
            Color cloth = kit.Vary(cover, 0.07f);
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 low = new Vector3(side * 1.08f, 1.3f, 0f), high = new Vector3(side * 0.98f, 2.2f, 0f), top = new Vector3(side * 0.42f, 2.56f, 0f);
                Vector3 At(Vector3 p, int bay, float z) => new Vector3(p.x, p.y - Sag(bay), z);
                kit.Paint(cloth).Patch(Vector3.right * side, new Vector3(low.x, low.y, a), At(high, i, a), At(high, i + 1, b), new Vector3(low.x, low.y, b));
                kit.Paint(cloth * 1.05f).Patch(new Vector3(side, 1.5f, 0f), At(high, i, a), At(top, i, a), At(top, i + 1, b), At(high, i + 1, b));
                // Seen through the open back.
                Vector3 In(Vector3 p) => p + new Vector3(side * -0.07f, -0.05f, 0f);
                kit.Paint(DARK * 1.6f).Patch(Vector3.left * side, In(new Vector3(low.x, low.y, a)), In(At(high, i, a)), In(At(high, i + 1, b)), In(new Vector3(low.x, low.y, b)));
            }
            kit.Paint(cloth * 1.1f).Patch(Vector3.up, new Vector3(-0.42f, 2.56f - Sag(i), a), new Vector3(0.42f, 2.56f - Sag(i), a), new Vector3(0.42f, 2.56f - Sag(i + 1), b), new Vector3(-0.42f, 2.56f - Sag(i + 1), b));
        }
        kit.Paint(cover * 0.8f).Patch(Vector3.forward, new Vector3(-1.08f, 1.3f, -0.12f), new Vector3(-0.98f, 2.2f, -0.12f), new Vector3(-0.42f, 2.56f, -0.12f), new Vector3(0.42f, 2.56f, -0.12f), new Vector3(0.98f, 2.2f, -0.12f), new Vector3(1.08f, 1.3f, -0.12f));
        // A patch in Sanctuary's blue, a mended tear, and the flaps tied back.
        kit.Paint(new Color(0.2f, 0.36f, 0.55f)).Patch(new Vector3(0.2f, 1f, 0f), new Vector3(-0.3f, 2.53f, -0.98f), new Vector3(0.36f, 2.53f, -0.94f), new Vector3(0.38f, 2.53f, -1.42f), new Vector3(-0.28f, 2.53f, -1.46f));
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(cover * 0.72f).Bone(new Vector3(side * 0.95f, 2.2f, -2.88f), new Vector3(side * 1.06f, 1.3f, -2.88f), 0.1f, 0.07f, 5);
        }
        kit.Paint(paint * 0.8f).Slab(new Vector3(0f, 0.53f, -3.04f), new Vector3(1.9f, 0.07f, 0.55f), new Vector3(-84f, 0f, 0f)); // The tailgate hangs down, so legs fit in front of it.
        kit.Paint(STEEL * 0.5f).Slab(0f, 0.52f, -2.92f, 1.9f, 0.18f, 0.14f);

        // What a long road needs
        kit.Paint(STEEL * 0.45f).Slab(0f, 2.2f, 0.5f, 1.7f, 0.05f, 1.1f);
        kit.Paint(OCHRE).Brick(new Vector3(-0.5f, 2.42f, 0.55f), new Vector3(0.28f, 0.42f, 0.5f), 0.05f).Brick(new Vector3(-0.16f, 2.42f, 0.55f), new Vector3(0.28f, 0.42f, 0.5f), 0.05f);
        kit.Paint(WOOD).Slab(new Vector3(0.45f, 2.38f, 0.5f), new Vector3(0.62f, 0.32f, 0.74f), new Vector3(0f, 7f, 0f));
        kit.Paint(TIRE).Lathe(new Vector3(0.42f, 1.5f, 2.1f), new Vector3(8f, 0f, 0f), Vector3.one, 9, false, new Vector2(0.42f, -0.1f), new Vector2(0.42f, 0.1f));
        kit.Paint(STEEL * 0.8f).Panel(new Vector3(0.42f, 1.615f, 2.09f), new Vector3(0f, 1f, 0.14f), 0.34f, 0.34f, 45f);
    }

    /// <summary>A short tanker for the fuel route, black with soot. The squad rides in the cage behind the tank.</summary>
    public static void FuelTanker(MeshKit kit)
    {
        Color paint = new Color(0.36f, 0.35f, 0.32f), cab = new Color(0.4f, 0.33f, 0.2f);
        Cab(kit, cab, 2.95f, 2.35f);
        kit.Paint(STEEL * 0.3f).Slab(0f, 0.8f, -0.4f, 1.5f, 0.3f, 7f);
        // The tank, its bands and hatches
        kit.Paint(paint).Lathe(new Vector3(0f, 2.05f, -0.2f), new Vector3(90f, 0f, 0f), new Vector3(1.08f, 1f, 0.95f), 10, false, new Vector2(0.8f, -1.95f), new Vector2(1.15f, -1.7f), new Vector2(1.15f, 1.6f), new Vector2(0.8f, 1.85f));
        foreach (float z in new[] { -1.4f, -0.2f, 1f }) kit.Paint(paint * 0.6f).Lathe(new Vector3(0f, 2.05f, z), new Vector3(90f, 0f, 0f), new Vector3(1.08f, 1f, 0.95f), 10, false, new Vector2(1.18f, -0.06f), new Vector2(1.18f, 0.06f));
        kit.Paint(STEEL * 0.55f).Slab(0f, 3.18f, -0.2f, 0.6f, 0.08f, 3f);
        foreach (float z in new[] { -0.9f, 0.5f }) kit.Paint(STEEL * 0.75f).Lathe(new Vector3(0f, 3.2f, z), Vector3.zero, Vector3.one, 7, false, new Vector2(0.27f, 0f), new Vector2(0.27f, 0.16f));
        kit.Paint(SOOT * 0.8f).Patch(new Vector3(0.5f, 1f, 0f), new Vector3(0.36f, 3.17f, -1.3f), new Vector3(0.92f, 2.86f, -1.2f), new Vector3(0.94f, 2.86f, -0.35f), new Vector3(0.38f, 3.17f, -0.5f));
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 normal = Vector3.right * side;
            kit.Paint(OCHRE * 1.2f).Panel(new Vector3(side * 1.26f, 2.05f, -0.2f), normal, 3.1f, 0.4f);
            kit.Paint(RUST).Panel(new Vector3(side * 1.275f, 1.98f, side * 0.7f), normal, 0.6f, 0.5f, 9f);
            kit.Paint(STEEL * 0.45f).Slab(side * 1.05f, 0.95f, -0.2f, 0.4f, 0.5f, 2f);
            foreach (float z in new[] { -1.9f, -3f }) Wheel(kit, side * 1f, z, 0.5f);
        }
        // The cage: sheet metal low, mesh above it, a canvas roof
        Shell(kit, STEEL * 0.55f, new Color(0.34f, 0.3f, 0.24f), 1.15f, 1.02f, 2.75f, -2.3f, -3.85f);
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = 0; i < 4; i++) kit.Paint(STEEL * 0.8f).Slab(side * 1.22f, 1.9f, -2.38f - i * 0.47f, 0.06f, 1.7f, 0.06f);
            kit.Paint(OCHRE).Slab(side * 1.23f, 1.45f, -3.08f, 0.06f, 0.12f, 1.5f);
        }
        Drum(kit, new Vector3(-0.75f, 2.83f, -2.75f), FADED_RED * 0.8f, true);
    }

    /// <summary>The truck that goes after the Foreman: a plow, welded plates and lamps to work by at night.</summary>
    public static void WorkTruck(MeshKit kit)
    {
        Color paint = new Color(0.5f, 0.36f, 0.14f), plate = STEEL * 0.62f;
        Cab(kit, paint, 2.95f, 2.4f);
        kit.Paint(STEEL * 0.3f).Slab(0f, 0.8f, -0.3f, 1.6f, 0.3f, 6.8f);
        // The plow, bent from use, its edge scraped bright
        for (int side = -1; side <= 1; side += 2)
        {
            var turn = new Vector3(-14f, side * 20f, 0f);
            kit.Paint(paint * 0.72f).Slab(new Vector3(side * 0.66f, 0.92f, 4.05f), new Vector3(1.42f, 1.05f, 0.12f), turn);
            kit.Paint(STEEL * 1.25f).Slab(new Vector3(side * 0.66f, 0.38f, 4.22f), new Vector3(1.42f, 0.14f, 0.16f), turn);
            kit.Paint(DARK * 2f).Slab(new Vector3(side * 0.66f, 1.46f, 3.93f), new Vector3(1.42f, 0.1f, 0.18f), turn);
            // Mesh and plates over the glass
            for (int i = 0; i < 3; i++) kit.Paint(STEEL * 0.5f).Slab(side * (0.2f + i * 0.33f), 2.25f, 3.08f, 0.05f, 0.95f, 0.06f);
            kit.Paint(plate).Slab(new Vector3(side * 1.24f, 1.6f, 2.15f), new Vector3(0.1f, 1f, 1.5f), new Vector3(0f, 0f, side * 2f));
        }
        kit.Paint(plate * 0.9f).Slab(0f, 1.85f, 3.09f, 2.1f, 0.2f, 0.08f);

        // An armored box, every plate from somewhere else
        Shell(kit, paint * 0.75f, plate * 0.85f, 1.18f, 1.02f, 2.85f, 1f, -3.55f);
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = 0; i < 3; i++)
            {
                Color sheet = kit.Vary(i == 1 ? RUST * 1.1f : plate, 0.1f);
                kit.Paint(sheet).Slab(new Vector3(side * 1.25f, 1.78f + kit.Range(-0.08f, 0.08f), 0.25f - i * 1.5f), new Vector3(0.08f, 1.25f, 1.4f), new Vector3(kit.Range(-3f, 3f), 0f, side * 3f));
                kit.Paint(DARK).Panel(new Vector3(side * 1.31f, 2.1f, 0.25f - i * 1.5f), Vector3.right * side, 0.6f, 0.12f); // A slit to shoot through.
            }
            foreach (float z in new[] { -1.4f, -2.65f }) Wheel(kit, side * 1f, z, 0.54f);
        }
        kit.Paint(RUST).Panel(new Vector3(-0.4f, 2.945f, -0.4f), Vector3.up, 1f, 1.3f, 6f);
        kit.Paint(SPRAY).Panel(new Vector3(0.3f, 2.95f, -2.3f), Vector3.up, 1.3f, 0.16f, 45f).Panel(new Vector3(0.3f, 2.955f, -2.3f), Vector3.up, 1.3f, 0.16f, -45f); // The Foreman, crossed out.
        // Lamps on a bar, and what a road crew carries
        kit.Paint(STEEL * 0.4f).Slab(0f, 3.02f, 2.2f, 2.1f, 0.08f, 0.1f);
        for (int i = 0; i < 4; i++)
        {
            float x = -0.84f + i * 0.56f;
            kit.Paint(DARK * 2f).Slab(x, 3.16f, 2.2f, 0.36f, 0.28f, 0.22f);
            kit.Paint(HEADLAMP, 0.9f).Panel(new Vector3(x, 3.16f, 2.325f), Vector3.forward, 0.28f, 0.2f);
        }
        kit.Paint(STEEL * 0.8f).Bone(new Vector3(0.75f, 3f, 0.7f), new Vector3(0.85f, 3f, -1.7f), 0.05f, 0.05f, 4).Bone(new Vector3(0.95f, 3f, 0.6f), new Vector3(0.6f, 3f, -1.4f), 0.05f, 0.05f, 4);
    }

    /// <summary>A medicine truck that has already been through Quarantine: scoured, dented, muddy and patched with plate.</summary>
    public static void MedicineTruck(MeshKit kit)
    {
        Color cream = new Color(0.47f, 0.44f, 0.36f), bare = STEEL * 0.75f, teal = TEAL * 0.85f;
        kit.Paint(STEEL * 0.3f).Slab(0f, 0.75f, -0.3f, 1.5f, 0.3f, 7.3f);
        // Cab, one corner pushed in, bars over the windshield
        kit.Paint(cream * 0.85f).Box(new Vector3(0f, 1.6f, 2.6f), new Vector3(2.25f, 1.9f, 1.9f), 0.18f, new Vector3(0f, 1.5f, 1f), 0.92f, 0.8f);
        kit.Paint(GLASS).Panel(new Vector3(0f, 2f, 3.47f), new Vector3(0f, 0.2f, 1f), 1.8f, 0.72f);
        for (int i = 0; i < 5; i++) kit.Paint(STEEL * 0.5f).Slab(new Vector3(-0.76f + i * 0.38f, 2f, 3.54f), new Vector3(0.06f, 0.86f, 0.06f), new Vector3(-11f, 0f, 0f));
        kit.Paint(RUST * 0.9f).Panel(new Vector3(0.35f, 2.565f, 2.6f), Vector3.up, 1f, 0.8f, 14f);
        kit.Paint(STEEL * 0.5f).Slab(new Vector3(0f, 0.78f, 3.72f), new Vector3(2.4f, 0.34f, 0.2f), new Vector3(0f, 2f, 1.5f)).Slab(0f, 1.3f, 3.72f, 1.9f, 0.1f, 0.1f);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(STEEL * 0.5f).Slab(side * 0.7f, 1.05f, 3.7f, 0.1f, 0.6f, 0.1f);
            kit.Paint(side < 0 ? HEADLAMP : DARK, side < 0 ? 0.9f : 0f).Panel(new Vector3(side * 0.82f, 1.14f, 3.6f), Vector3.forward, 0.32f, 0.24f); // One lamp is broken.
            kit.Paint(GLASS).Panel(new Vector3(side * 1.16f, 2f, 2.6f), Vector3.right * side, 0.8f, 0.55f);
        }

        // The box
        Shell(kit, cream, cream * 0.92f, 1.24f, 1f, 3.2f, 1.5f, -3.75f);
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 normal = Vector3.right * side;
            float x = side * 1.33f;
            kit.Paint(teal).Panel(new Vector3(x, 1.55f, -1.1f), normal, 5.1f, 0.46f);
            Cross(kit, new Vector3(x, 2.5f, -0.4f), normal, 1f, teal);
            // A crooked plate welded over a hole, the paint around it scoured to metal, rust running down, mud from the road.
            kit.Paint(bare).Panel(new Vector3(x + side * 0.012f, 2.4f, -2.5f), normal, 1.5f, 1.2f, 7f * side);
            kit.Paint(STEEL * 0.5f).Slab(new Vector3(x + side * 0.03f, 2.35f, -2.55f), new Vector3(0.06f, 0.85f, 1f), new Vector3(-9f * side, 0f, 0f));
            for (int i = 0; i < 5; i++)
            {
                float z = 1.1f - i * 1.05f + kit.Range(-0.25f, 0.25f), high = kit.Range(0.5f, 1.1f);
                kit.Paint(kit.Vary(RUST, 0.15f)).Panel(new Vector3(x + side * 0.02f, 3.12f - high * 0.5f, z), normal, kit.Range(0.12f, 0.3f), high);
            }
            kit.Paint(MUD).Patch(normal, new Vector3(x + side * 0.024f, 0.92f, 1.45f), new Vector3(x + side * 0.024f, 1.35f, 1.3f), new Vector3(x + side * 0.024f, 1.2f, 0.2f), new Vector3(x + side * 0.024f, 1.6f, -1.5f), new Vector3(x + side * 0.024f, 1.42f, -2.6f), new Vector3(x + side * 0.024f, 1.75f, -3.6f), new Vector3(x + side * 0.024f, 0.92f, -3.7f));
            kit.Paint(STEEL * 0.4f).Slab(side * 1.2f, 0.72f, -0.5f, 0.14f, 0.5f, 2.6f); // Skirts, so nothing crawls under.
            foreach (float z in new[] { 2.5f, -2.6f }) Wheel(kit, side * 1.02f, z, 0.54f);
        }
        // The roof is what the player sees most: a faded cross mended with tape, rust, a plate, and crates under a net.
        Color grime = Color.Lerp(cream, MUD, 0.55f), scoured = Color.Lerp(cream, bare, 0.6f);
        void Stain(Color color, float y, params float[] xz)
        {
            var corners = new Vector3[xz.Length / 2];
            for (int i = 0; i < corners.Length; i++) corners[i] = new Vector3(xz[i * 2], y, xz[i * 2 + 1]);
            kit.Paint(color).Patch(Vector3.up, corners);
        }
        Stain(grime, 3.293f, -1.28f, 1.5f, 1.28f, 1.5f, 1.1f, 0.1f, 0.3f, -0.5f, -0.6f, -0.2f, -1.28f, -0.9f);
        Stain(grime * 0.8f, 3.294f, -1.28f, -1.5f, -0.7f, -1.9f, -0.85f, -2.9f, -1.28f, -3.2f);
        Stain(grime * 0.9f, 3.294f, 1.28f, -1.7f, 0.85f, -2.2f, 0.95f, -3f, 0.3f, -3.45f, 0.2f, -3.78f, 1.28f, -3.78f);
        Stain(scoured, 3.295f, 0.1f, -0.6f, 0.75f, -0.35f, 1.05f, -0.8f, 0.5f, -1.05f);
        Cross(kit, new Vector3(0f, 3.3f, -2.55f), Vector3.up, 1.5f, teal * 0.9f);
        Stain(scoured * 0.95f, 3.307f, -0.75f, -2.3f, -0.45f, -2.45f, -0.5f, -2.85f, -0.8f, -2.75f); // Part of the cross is gone.
        Stain(DARK * 1.3f, 3.308f, 0.95f, -3.1f, 1.29f, -2.8f, 1.29f, -3.55f, 1.05f, -3.5f); // Torn open, with the metal bent up around it.
        kit.Paint(RUST).Slab(new Vector3(0.98f, 3.36f, -3.3f), new Vector3(0.05f, 0.2f, 0.45f), new Vector3(0f, -12f, 28f));
        kit.Paint(bare * 0.7f).Slab(new Vector3(1.24f, 3.24f, 0.95f), new Vector3(0.22f, 0.2f, 1f), new Vector3(0f, 4f, -24f)).Slab(new Vector3(-1.3f, 3.2f, -3.4f), new Vector3(0.12f, 0.34f, 0.7f), new Vector3(5f, 0f, 10f)); // Dented edges, straightened with plate.
        kit.Paint(PAPER * 0.8f).Panel(new Vector3(0.3f, 3.312f, -2.4f), Vector3.up, 0.95f, 0.13f, 38f).Panel(new Vector3(-0.35f, 3.314f, -2.75f), Vector3.up, 0.7f, 0.13f, -20f);
        kit.Paint(RUST * 0.95f).Panel(new Vector3(0.75f, 3.296f, -1.25f), Vector3.up, 0.85f, 0.7f, 17f).Panel(new Vector3(-0.95f, 3.296f, -3.2f), Vector3.up, 0.5f, 0.75f, -8f);
        kit.Paint(bare * 0.8f).Slab(new Vector3(-0.75f, 3.31f, -1.35f), new Vector3(0.9f, 0.05f, 0.75f), new Vector3(0f, 11f, 0f));
        kit.Paint(WOOD).Slab(new Vector3(-0.45f, 3.52f, 0.55f), new Vector3(1f, 0.5f, 1f), new Vector3(0f, 5f, 0f));
        kit.Paint(CANVAS * 0.9f).Brick(new Vector3(0.55f, 3.48f, 0.4f), new Vector3(0.8f, 0.42f, 1.3f), 0.1f, new Vector3(0f, -6f, 0f));
        foreach (float z in new[] { 0.15f, 0.8f }) kit.Paint(DARK * 2.4f).Slab(0f, 3.79f, z, 1.85f, 0.05f, 0.08f);
    }

    /// <summary>The ambulance built to get into the Wards and out again. Bigger and heavier than any wreck beside the road.</summary>
    public static void ArmoredAmbulance(MeshKit kit)
    {
        Color cream = new Color(0.5f, 0.48f, 0.42f), plate = STEEL * 0.58f, teal = TEAL * 1.05f;
        kit.Paint(STEEL * 0.3f).Slab(0f, 0.7f, 0f, 1.6f, 0.3f, 6.2f);
        kit.Paint(cream * 0.9f).Box(new Vector3(0f, 1.35f, 2.3f), new Vector3(2.2f, 1.2f, 1.9f), 0.16f, default, 0.94f, 0.9f);
        kit.Paint(cream * 0.8f).Brick(new Vector3(0f, 2.15f, 1.65f), new Vector3(2.15f, 0.85f, 1.3f), 0.04f, default, 0.9f, 0.72f);
        kit.Paint(GLASS).Panel(new Vector3(0f, 2.17f, 2.24f), new Vector3(0f, 0.4f, 1f), 1.75f, 0.62f);
        for (int i = 0; i < 3; i++) kit.Paint(plate).Slab(new Vector3(0f, 1.98f + i * 0.2f, 2.36f - i * 0.08f), new Vector3(1.95f, 0.07f, 0.07f), default);
        kit.Paint(plate).Slab(new Vector3(0f, 1.98f, 2.55f), new Vector3(1.5f, 0.06f, 1f), new Vector3(4f, 0f, 0f)); // A plate over the engine.
        // Bull bar
        kit.Paint(STEEL * 0.45f).Slab(0f, 0.78f, 3.42f, 2.4f, 0.4f, 0.22f).Slab(0f, 1.32f, 3.46f, 2f, 0.12f, 0.12f).Slab(0f, 1.62f, 3.4f, 1.7f, 0.1f, 0.1f);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(STEEL * 0.45f).Slab(side * 0.55f, 1.2f, 3.45f, 0.12f, 0.9f, 0.12f);
            kit.Paint(HEADLAMP, 0.9f).Panel(new Vector3(side * 0.86f, 1.38f, 3.28f), Vector3.forward, 0.34f, 0.24f);
        }

        Shell(kit, cream, cream * 0.95f, 1.22f, 0.98f, 2.95f, 1.05f, -3.15f);
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 normal = Vector3.right * side;
            float x = side * 1.31f;
            kit.Paint(teal).Panel(new Vector3(x, 1.72f, -1.05f), normal, 4.1f, 0.3f);
            Cross(kit, new Vector3(x, 2.38f, -2.3f), normal, 0.85f, teal);
            // A barred window, armor down to the wheels, scratches where something tried to get in.
            kit.Paint(GLASS).Panel(new Vector3(x + side * 0.005f, 2.38f, -0.2f), normal, 1.3f, 0.55f);
            for (int i = 0; i < 4; i++) kit.Paint(plate).Slab(x + side * 0.03f, 2.38f, 0.28f - i * 0.32f, 0.06f, 0.68f, 0.06f);
            kit.Paint(plate).Slab(new Vector3(side * 1.3f, 1.12f, -0.4f), new Vector3(0.1f, 0.78f, 1.9f), new Vector3(0f, 0f, side * 5f)).Slab(new Vector3(side * 1.16f, 1.25f, 2.1f), new Vector3(0.1f, 0.6f, 1.2f), new Vector3(0f, 0f, side * 5f));
            for (int i = 0; i < 4; i++) kit.Paint(BARE).Panel(new Vector3(x + side * 0.02f, 1.95f, -1.35f - i * 0.13f), normal, 0.045f, 0.8f - i * 0.1f, 24f);
            kit.Paint(MUD).Panel(new Vector3(x + side * 0.01f, 1.12f, -2.75f), normal, 0.75f, 0.42f);
            foreach (float z in new[] { 2.1f, -2f }) Wheel(kit, side * 1.02f, z, 0.54f);
        }
        // Roof: a big cross to be seen from above, a patch, and lamps that no longer turn
        Cross(kit, new Vector3(0f, 3.05f, -1.75f), Vector3.up, 1.55f, teal);
        kit.Paint(plate * 1.1f).Slab(new Vector3(0.72f, 3.06f, -2.65f), new Vector3(0.75f, 0.06f, 0.65f), new Vector3(0f, 14f, 0f));
        kit.Paint(RUST).Panel(new Vector3(-0.8f, 3.046f, -0.45f), Vector3.up, 0.55f, 0.75f, -12f);
        kit.Paint(DARK * 2f).Slab(0f, 3.1f, 0.65f, 1.9f, 0.12f, 0.36f);
        for (int side = -1; side <= 1; side += 2) kit.Paint(teal * 1.35f).Slab(side * 0.6f, 3.26f, 0.65f, 0.55f, 0.22f, 0.32f);
        kit.Paint(CANVAS).Tube(new Vector3(-0.55f, 3.2f, -3f), new Vector3(0.45f, 3.2f, -3f), 0.16f, 0.16f);
    }

    private static readonly Color BARE = STEEL * 1.1f;

    // An upright cab with a short nose. Middle is where it stands, wide is how wide.
    private static void Cab(MeshKit kit, Color paint, float front, float wide)
    {
        float half = wide * 0.5f;
        kit.Paint(paint).Box(new Vector3(0f, 1.75f, 2.1f), new Vector3(wide, 1.9f, 1.75f), 0.16f, default, 0.95f, 0.88f);
        kit.Paint(paint * 0.75f).Panel(new Vector3(-0.3f, 2.71f, 2.05f), Vector3.up, 1.1f, 0.9f, 8f);
        kit.Paint(GLASS).Panel(new Vector3(0f, 2.25f, front + 0.035f), new Vector3(0f, 0.12f, 1f), wide * 0.8f, 0.72f);
        kit.Paint(STEEL * 0.45f).Panel(new Vector3(0f, 1.35f, front + 0.05f), Vector3.forward, 1.1f, 0.6f).Slab(0f, 0.8f, front + 0.2f, wide, 0.36f, 0.24f);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(GLASS).Panel(new Vector3(side * (half - 0.01f), 2.2f, 2.15f), Vector3.right * side, 0.85f, 0.62f);
            kit.Paint(HEADLAMP, 0.9f).Panel(new Vector3(side * 0.88f, 1.25f, front + 0.055f), Vector3.forward, 0.34f, 0.26f);
            kit.Paint(MUD).Panel(new Vector3(side * (half + 0.012f), 1.05f, 2.1f), Vector3.right * side, 1.5f, 0.34f);
            kit.Paint(STEEL * 0.8f).Bone(new Vector3(side * 0.95f, 1.4f, 1.12f), new Vector3(side * 0.95f, 3.05f, 1.12f), 0.08f, 0.08f, 5);
            Wheel(kit, side * 1f, 2.15f, 0.52f);
        }
    }

    // Walls, a floor and a roof, open and dark at the back.
    private static void Shell(MeshKit kit, Color walls, Color roof, float half, float floor, float top, float front, float back)
    {
        float deep = front - back, middle = (front + back) * 0.5f, high = top - floor, centre = (top + floor) * 0.5f;
        kit.Paint(walls * 0.7f).Slab(0f, floor - 0.06f, middle, half * 2f + 0.1f, 0.12f, deep);
        kit.Paint(walls).Slab(0f, centre, front - 0.05f, half * 2f, high, 0.1f);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(walls).Slab(side * half, centre, middle, 0.1f, high, deep);
            kit.Paint(DARK * 1.5f).Panel(new Vector3(side * (half - 0.06f), centre, middle), Vector3.left * side, deep - 0.02f, high);
            kit.Paint(walls * 0.6f).Slab(side * (half - 0.02f), centre, back - 0.02f, 0.16f, high, 0.08f);
        }
        kit.Paint(DARK * 1.2f).Panel(new Vector3(0f, floor + 0.012f, middle), Vector3.up, half * 2f - 0.12f, deep - 0.02f);
        kit.Paint(DARK).Panel(new Vector3(0f, centre, front - 0.12f), Vector3.back, half * 2f - 0.1f, high);
        kit.Paint(roof).Slab(0f, top + 0.04f, middle, half * 2f + 0.14f, 0.1f, deep + 0.12f);
        kit.Paint(DARK * 1.2f).Panel(new Vector3(0f, top - 0.02f, middle), Vector3.down, half * 2f - 0.1f, deep);
        kit.Paint(STEEL * 0.5f).Slab(0f, floor - 0.35f, back - 0.18f, 1.5f, 0.08f, 0.36f); // A step.
    }
    /// <summary>The glass of two brake lights, lit.</summary>
    public static void BrakeLights(MeshKit kit, float x, float y, float z)
    {
        for (int side = -1; side <= 1; side += 2) kit.Paint(new Color(1f, 0.1f, 0.04f), 1f).Slab(side * x, y, z, 0.26f, 0.2f, 0.08f);
    }
}
