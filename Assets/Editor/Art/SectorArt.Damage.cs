using System.Collections.Generic;
using UnityEngine;
using static SceneryKit;

/// <summary>
/// What years without repairs do to a road: cracks that branch and lift the plates beside them, fields of broken asphalt, potholes
/// with gravel in them, and edges that crumble. In meters, on the layer of the painted lines, so the paint breaks too. It
/// is only a few centimeters high, gray and dry. Nobody sinks in, and nothing looks like acid or a warning.
/// </summary>
public static partial class SectorArt
{
    private const float LAYER = -0.026f; // The lines lie 3 cm above the road.

    /// <summary>From 0, whole, to 1, shattered. It gets worse with every sector, and the first road is dirt.</summary>
    private static float Decay(int stage) => stage <= 1 ? 0f : stage <= 5 ? 0.2f + (stage - 2) * 0.05f : stage <= 15 ? 0.42f + (stage - 6) * 0.022f : 0.7f + (stage - 16) * 0.021f;

    /// <summary>Tone is the color of the road, which every broken piece shares.</summary>
    private static void Damage(MeshKit kit, int stage, Color tone)
    {
        float decay = Decay(stage);
        if (decay <= 0f) return;
        Color under = Color.Lerp(tone * 0.62f, new Color(0.3f, 0.25f, 0.2f), 0.45f); // Gravel and earth.
        kit.At(new Vector3(0f, LAYER, 0f)).Limb(0f);
        for (int i = 0; i < Mathf.RoundToInt(Mathf.Lerp(3f, 9f, decay)); i++) Crack(kit, new Vector2(kit.Range(-4.3f, 4.3f), Mathf.Lerp(-23f, 23f, (i + kit.Range(0.1f, 0.9f)) / Mathf.Lerp(3f, 9f, decay))), kit.Range(0f, Mathf.PI * 2f), kit.Range(2f, 3.4f) + decay * 2f, 0.05f + decay * 0.05f, tone, 2);
        for (int i = 0; i < Mathf.RoundToInt(Mathf.Lerp(0.6f, 4.4f, decay)); i++) Field(kit, new Vector2(kit.Range(-3.9f, 3.9f), kit.Range(-22f, 22f)), kit.Range(0.6f, 1f) + decay * 0.5f, tone, under);
        for (int i = 0; i < Mathf.RoundToInt(Mathf.Lerp(0f, 5f, decay)); i++) Pothole(kit, new Vector2((kit.Range(0f, 1f) < 0.5f ? -1f : 1f) * kit.Range(0.7f, 4.1f), kit.Range(-23f, 23f)), kit.Range(0.28f, 0.42f) + decay * 0.2f, tone, under);
        for (int side = -1; side <= 1; side += 2) for (int i = 0; i < Mathf.RoundToInt(Mathf.Lerp(2f, 8f, decay)); i++) Edge(kit, side, kit.Range(-23f, 23f), kit.Range(0.9f, 1.6f) + decay * 1.4f, tone, under);
        kit.At(Vector3.zero);
    }

    // A dark gap that wanders and gets thinner. Along it one plate has come up a little: its edge catches the light.
    private static void Crack(MeshKit kit, Vector2 at, float heading, float length, float wide, Color tone, int branches)
    {
        const float PIECE = 0.42f;
        int pieces = Mathf.Max(3, Mathf.RoundToInt(length / PIECE));
        float raised = kit.Range(0f, 1f) < 0.5f ? -1f : 1f, lift = kit.Range(0.012f, 0.03f);
        Vector2 last = at;
        float lastWide = wide * 0.35f;
        for (int i = 1; i <= pieces; i++)
        {
            heading += kit.Range(-0.62f, 0.62f);
            Vector2 way = new Vector2(Mathf.Cos(heading), Mathf.Sin(heading)), next = last + way * (PIECE * kit.Range(0.7f, 1.3f)), side = new Vector2(-way.y, way.x);
            if (Mathf.Abs(next.x) > 4.8f || Mathf.Abs(next.y) > 24.6f) return;
            float share = i / (float)pieces, nextWide = wide * Mathf.Sin(Mathf.Clamp01(1f - share) * Mathf.PI * 0.5f + 0.12f) * kit.Range(0.6f, 1.25f);
            Vector3 On(Vector2 point, float high) => new Vector3(point.x, high, point.y);
            kit.Paint(tone * 0.36f).Patch(Vector3.up, On(last - side * lastWide * 0.5f, 0.004f), On(next - side * nextWide * 0.5f, 0.004f), On(next + side * nextWide * 0.5f, 0.004f), On(last + side * lastWide * 0.5f, 0.004f));
            // The raised plate slopes back down to the road.
            Vector2 edge = side * raised;
            float slope = 0.13f + wide * 0.6f;
            kit.Paint(kit.Vary(tone * 1.05f, 0.04f)).Patch(Vector3.up, On(last + edge * lastWide * 0.5f, lift * (1f - share * 0.6f)), On(next + edge * nextWide * 0.5f, lift * (1f - share)), On(next + edge * (nextWide * 0.5f + slope), 0.003f), On(last + edge * (lastWide * 0.5f + slope), 0.003f));
            // And its broken side, toward the gap.
            kit.Paint(tone * 1.42f).Patch(On(-edge, 0.4f), On(last + edge * lastWide * 0.36f, 0.005f), On(next + edge * nextWide * 0.36f, 0.005f), On(next + edge * nextWide * 0.5f, lift * (1f - share)), On(last + edge * lastWide * 0.5f, lift * (1f - share * 0.6f)));
            if (branches > 0 && i > 1 && i < pieces - 1 && kit.Range(0f, 1f) < 0.42f) Crack(kit, next, heading + (kit.Range(0f, 1f) < 0.5f ? -1f : 1f) * kit.Range(0.7f, 1.3f), length * (1f - share) * kit.Range(0.4f, 0.75f), nextWide * 0.75f, tone, branches - 1);
            if (kit.Range(0f, 1f) < 0.16f) Shard(kit, next + edge * -kit.Range(0.1f, 0.3f), kit.Range(0.07f, 0.16f), tone);
            last = next;
            lastWide = nextWide;
        }
    }

    // A piece that came loose. Flat on one side, and never quite level.
    private static void Shard(MeshKit kit, Vector2 at, float size, Color tone) => kit.Paint(kit.Vary(tone * 1.05f, 0.12f)).Slab(new Vector3(at.x, 0.022f, at.y), new Vector3(size * kit.Range(0.8f, 1.5f), 0.045f, size), new Vector3(kit.Range(-13f, 13f), kit.Range(0f, 180f), kit.Range(-13f, 13f)));

    // Where too much weight stood for too long: the surface broke into plates that rock on what is left below. Cracks run out of it.
    private static void Field(MeshKit kit, Vector2 at, float radius, Color tone, Color under)
    {
        float step = kit.Range(0.36f, 0.44f);
        int reach = Mathf.CeilToInt(radius * 1.4f / step);
        var seeds = new List<Vector2>();
        for (int y = -reach; y <= reach; y++) for (int x = -reach; x <= reach; x++) if (kit.Range(0f, 1f) > 0.14f) seeds.Add(at + new Vector2(x + kit.Range(-0.48f, 0.48f), (y + kit.Range(-0.48f, 0.48f)) * 1.2f) * step);
        foreach (Vector2 seed in seeds)
        {
            // Everything that is closer to this seed than to any other: that is how dry ground and old asphalt break.
            var cell = new List<Vector2> { seed + new Vector2(-2f, -2f) * step, seed + new Vector2(-2f, 2f) * step, seed + new Vector2(2f, 2f) * step, seed + new Vector2(2f, -2f) * step };
            foreach (Vector2 other in seeds)
            {
                Vector2 way = other - seed;
                if (way == Vector2.zero || way.magnitude > step * 4f) continue;
                cell = Cut(cell, (seed + other) * 0.5f, way);
            }
            if (cell.Count > 2) Plate(kit, at, radius, tone, under, cell.ToArray());
        }
        float start = kit.Range(0f, 2f);
        for (int i = 0; i < 4; i++)
        {
            float angle = start + i * 1.57f + kit.Range(-0.4f, 0.4f);
            Crack(kit, at + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle) * 1.25f) * radius * 0.85f, angle, kit.Range(0.8f, 1.8f), 0.05f, tone, 1);
        }
    }

    // Keeps the part of a shape on the near side of a line.
    private static List<Vector2> Cut(List<Vector2> shape, Vector2 line, Vector2 away)
    {
        var kept = new List<Vector2>();
        for (int i = 0; i < shape.Count; i++)
        {
            Vector2 a = shape[i], b = shape[(i + 1) % shape.Count];
            float from = Vector2.Dot(a - line, away), to = Vector2.Dot(b - line, away);
            if (from <= 0f) kept.Add(a);
            if (from < 0f != to < 0f && !Mathf.Approximately(from, to)) kept.Add(Vector2.Lerp(a, b, from / (from - to)));
        }
        return kept;
    }

    private static void Plate(MeshKit kit, Vector2 field, float radius, Color tone, Color under, params Vector2[] corners)
    {
        Vector2 middle = Vector2.zero, off;
        foreach (Vector2 corner in corners) middle += corner / corners.Length;
        off = middle - field;
        float share = new Vector2(off.x, off.y / 1.25f).magnitude / radius;
        if (share > kit.Range(0.74f, 1.08f)) return; // Round, with a ragged edge.
        foreach (Vector2 corner in corners) if (Mathf.Abs(corner.x) > 4.85f || Mathf.Abs(corner.y) > 24.8f) return;
        Vector3 On(Vector2 point, float high) => new Vector3(point.x, high, point.y);
        bool isGone = kit.Range(0f, 1f) < 0.11f * (1.2f - share);
        kit.Paint(isGone ? kit.Vary(under * 0.8f, 0.1f) : tone * 0.42f).Patch(Vector3.up, System.Array.ConvertAll(corners, corner => On(corner, 0.003f)));
        if (isGone) return;
        // Tight at the rim, loose in the middle.
        float shrink = Mathf.Lerp(0.89f, 0.95f, share), high = Mathf.Lerp(kit.Range(0.01f, 0.026f), 0.008f, share);
        Vector2 tilt = new Vector2(kit.Range(-0.09f, 0.09f), kit.Range(-0.09f, 0.09f)) * (1.1f - share);
        var top = new Vector3[corners.Length];
        for (int i = 0; i < top.Length; i++)
        {
            Vector2 corner = Vector2.Lerp(middle, corners[i], shrink);
            top[i] = On(corner, Mathf.Clamp(high + Vector2.Dot(corner - middle, tilt), 0.006f, 0.045f));
        }
        kit.Paint(kit.Vary(tone, 0.07f)).Patch(Vector3.up, top);
        for (int i = 0; i < top.Length; i++)
        {
            Vector3 a = top[i], b = top[(i + 1) % top.Length], outward = (a + b) * 0.5f - On(middle, 0f);
            if (a.y + b.y > 0.03f) kit.Paint(tone * 1.3f).Patch(new Vector3(outward.x, 0.1f, outward.z), a, b, new Vector3(b.x, 0.004f, b.z), new Vector3(a.x, 0.004f, a.z));
        }
    }

    // A ring of broken surface, gravel inside, and what was thrown out of it.
    private static void Pothole(MeshKit kit, Vector2 at, float radius, Color tone, Color under)
    {
        const int SIDES = 9;
        var rim = new Vector2[SIDES];
        for (int i = 0; i < SIDES; i++)
        {
            float angle = i * Mathf.PI * 2f / SIDES;
            rim[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle) * 1.35f) * radius * kit.Range(0.74f, 1.18f);
        }
        Vector3 On(Vector2 point, float share, float high) => new Vector3(at.x + point.x * share, high, at.y + point.y * share);
        for (int i = 0; i < SIDES; i++)
        {
            Vector2 a = rim[i], b = rim[(i + 1) % SIDES];
            Vector3 inward = -new Vector3(a.x + b.x, 0f, a.y + b.y).normalized;
            kit.Paint(kit.Vary(tone * 0.92f, 0.05f)).Patch(Vector3.up, On(a, 1.45f, 0.003f), On(b, 1.45f, 0.003f), On(b, 1.04f, 0.03f), On(a, 1.04f, 0.03f));
            kit.Paint(tone * 1.4f).Patch(inward + Vector3.up * 0.5f, On(a, 1.04f, 0.03f), On(b, 1.04f, 0.03f), On(b, 0.92f, 0.005f), On(a, 0.92f, 0.005f));
            // Darker toward the side the light does not reach.
            kit.Paint(kit.Vary(under * (a.y + b.y > 0f ? 0.62f : 0.85f), 0.06f)).Patch(Vector3.up, On(a, 0.94f, 0.005f), On(b, 0.94f, 0.005f), On(Vector2.zero, 0f, 0.004f));
        }
        for (int i = 0; i < 6; i++) kit.Paint(kit.Vary(under * 1.5f, 0.18f)).Slab(On(rim[i % SIDES], kit.Range(0.1f, 0.7f), 0.012f), Vector3.one * kit.Range(0.03f, 0.07f), new Vector3(20f, kit.Range(0f, 90f), 10f));
        for (int i = 0; i < 4; i++) Shard(kit, at + rim[kit.Range(0f, 1f) < 0.5f ? i : i + 4] * kit.Range(1.3f, 1.9f), kit.Range(0.06f, 0.13f), tone);
    }

    // The road does not end in a line. Pieces broke off, and earth shows.
    private static void Edge(MeshKit kit, int side, float z, float length, Color tone, Color under)
    {
        const int PARTS = 6;
        float Deep(int i) => i == 0 || i == PARTS ? 0f : kit.Range(0.15f, 0.5f);
        float last = Deep(0);
        for (int i = 1; i <= PARTS; i++)
        {
            float next = Deep(i), from = z + (i - 1) * length / PARTS, to = z + i * length / PARTS;
            if (to > 24.8f) return;
            Vector3 At(float deep, float along, float high) => new Vector3(side * (4.96f - deep), high, along);
            kit.Paint(kit.Vary(under, 0.08f)).Patch(Vector3.up, At(0f, from, 0.004f), At(0f, to, 0.004f), At(next, to, 0.004f), At(last, from, 0.004f));
            kit.Paint(tone * 1.36f).Patch(new Vector3(side, 0.5f, 0f), At(last, from, 0.02f), At(next, to, 0.02f), At(next - 0.05f, to, 0.004f), At(last - 0.05f, from, 0.004f));
            if (kit.Range(0f, 1f) < 0.5f) Shard(kit, new Vector2(side * (4.8f - kit.Range(0f, 0.25f)), kit.Range(from, to)), kit.Range(0.08f, 0.2f), tone);
            last = next;
        }
    }
}
