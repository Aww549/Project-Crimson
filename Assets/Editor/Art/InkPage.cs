using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// A sheet of paper to draw on by hand: lines that wobble a little, fills, and letters made of strokes. Everything is in units of
/// the canvas, from the lower left corner.
/// </summary>
public class InkPage
{
    private readonly int wide, high;
    private readonly float scale;
    private readonly Color[] pixels;
    private readonly System.Random random;

    public InkPage(float width, float height, float scale, int seed)
    {
        this.scale = scale;
        wide = Mathf.RoundToInt(width * scale);
        high = Mathf.RoundToInt(height * scale);
        pixels = new Color[wide * high];
        random = new System.Random(seed);
    }

    public float Range(float from, float to) => Mathf.Lerp(from, to, (float)random.NextDouble());

    /// <summary>Paints the whole sheet. Gets every point in units.</summary>
    public void Paper(System.Func<Vector2, Color> color)
    {
        for (int y = 0; y < high; y++) for (int x = 0; x < wide; x++) pixels[y * wide + x] = color(new Vector2((x + 0.5f) / scale, (y + 0.5f) / scale));
    }

    private void Blend(int x, int y, Color color, float cover)
    {
        if (x < 0 || y < 0 || x >= wide || y >= high || cover <= 0f) return;
        Color under = pixels[y * wide + x];
        float over = Mathf.Clamp01(cover) * color.a, all = over + under.a * (1f - over);
        if (all <= 0f) return;
        Color mixed = (color * over + under * (under.a * (1f - over))) / all;
        mixed.a = all;
        pixels[y * wide + x] = mixed;
    }

    // Drawing
    #region
    /// <summary>One pull of the pen through all points. Wobble is how far the hand strays.</summary>
    public InkPage Stroke(float width, Color color, float wobble, params Vector2[] points)
    {
        const float PIECE = 13f;
        float own = Range(0f, 100f), walked = 0f;
        Vector2? last = null;
        for (int i = 1; i < points.Length; i++)
        {
            Vector2 way = points[i] - points[i - 1], side = new Vector2(-way.y, way.x).normalized;
            int pieces = Mathf.Max(1, Mathf.CeilToInt(way.magnitude / PIECE));
            for (int piece = i == 1 ? 0 : 1; piece <= pieces; piece++)
            {
                float share = piece / (float)pieces;
                Vector2 at = points[i - 1] + way * share + side * ((Mathf.PerlinNoise(own + (walked + way.magnitude * share) * 0.021f, own) - 0.5f) * 2f * wobble);
                if (last.HasValue) Capsule(last.Value, at, width * 0.5f * Mathf.Lerp(0.8f, 1.15f, Mathf.PerlinNoise(own, (walked + way.magnitude * share) * 0.03f)), color);
                last = at;
            }
            walked += way.magnitude;
        }
        return this;
    }

    private void Capsule(Vector2 a, Vector2 b, float radius, Color color)
    {
        a *= scale;
        b *= scale;
        radius *= scale;
        Vector2 way = b - a;
        for (int y = Mathf.FloorToInt(Mathf.Min(a.y, b.y) - radius - 1f); y <= Mathf.Max(a.y, b.y) + radius + 1f; y++)
        {
            for (int x = Mathf.FloorToInt(Mathf.Min(a.x, b.x) - radius - 1f); x <= Mathf.Max(a.x, b.x) + radius + 1f; x++)
            {
                var point = new Vector2(x + 0.5f, y + 0.5f);
                float share = way.sqrMagnitude > 0f ? Mathf.Clamp01(Vector2.Dot(point - a, way) / way.sqrMagnitude) : 0f;
                float cover = Mathf.Clamp01(radius + 0.5f - (point - a - way * share).magnitude);
                // Two pieces of one line overlap at their ends, so only the darker one counts there.
                if (cover > 0f && !(share <= 0f && way.sqrMagnitude > 1f)) Blend(x, y, color, cover);
            }
        }
    }

    public InkPage Fill(Color color, params Vector2[] corners)
    {
        Vector2 low = corners[0], top = corners[0];
        foreach (Vector2 corner in corners)
        {
            low = Vector2.Min(low, corner);
            top = Vector2.Max(top, corner);
        }
        for (int y = Mathf.FloorToInt(low.y * scale); y <= top.y * scale; y++)
        {
            for (int x = Mathf.FloorToInt(low.x * scale); x <= top.x * scale; x++)
            {
                var point = new Vector2((x + 0.5f) / scale, (y + 0.5f) / scale);
                bool isInside = false;
                for (int i = 0, j = corners.Length - 1; i < corners.Length; j = i++)
                {
                    if (corners[i].y > point.y != corners[j].y > point.y && point.x < (corners[j].x - corners[i].x) * (point.y - corners[i].y) / (corners[j].y - corners[i].y) + corners[i].x) isInside = !isInside;
                }
                if (isInside) Blend(x, y, color, 1f);
            }
        }
        return this;
    }

    /// <summary>A circle drawn by hand. It never quite closes, and more turns make it bolder.</summary>
    public InkPage Circle(Vector2 at, float radius, float width, Color color, float turns = 1.04f, float flat = 1f)
    {
        int steps = Mathf.CeilToInt(26 * turns);
        float start = Range(0f, 6f), drift = radius * 0.05f;
        var points = new Vector2[steps + 1];
        for (int i = 0; i <= steps; i++)
        {
            float angle = start + i / 26f * Mathf.PI * 2f, own = radius + drift * Mathf.Sin(i * 0.37f + start);
            points[i] = at + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle) * flat) * own;
        }
        return Stroke(width, color, radius * 0.03f, points);
    }

    public InkPage Disc(Vector2 at, float radius, Color color)
    {
        Capsule(at, at, radius, color);
        return this;
    }
    #endregion

    // Letters
    #region
    // Two digits are a point on a grid of 5 by 7. A semicolon lifts the pen.
    private static readonly Dictionary<char, string> LETTERS = new Dictionary<char, string>
    {
        ['A'] = "00 26 40;12 32", ['B'] = "00 06 36 45 44 33 03;33 42 41 30 00", ['C'] = "45 36 16 05 01 10 30 41", ['D'] = "00 06 26 45 41 20 00", ['E'] = "46 06 00 40;03 33", ['F'] = "46 06 00;03 33",
        ['G'] = "45 36 16 05 01 10 30 41 43 23", ['H'] = "00 06;40 46;03 43", ['I'] = "20 26", ['J'] = "36 31 20 10 01", ['K'] = "00 06;46 03 40", ['L'] = "06 00 40", ['M'] = "00 06 23 46 40", ['N'] = "00 06 40 46",
        ['O'] = "16 05 01 10 30 41 45 36 16", ['P'] = "00 06 36 45 44 33 03", ['Q'] = "16 05 01 10 30 41 45 36 16;31 50", ['R'] = "00 06 36 45 44 33 03;23 40", ['S'] = "45 36 16 05 04 13 33 42 41 30 10 01",
        ['T'] = "06 46;26 20", ['U'] = "06 01 10 30 41 46", ['V'] = "06 20 46", ['W'] = "06 10 23 30 46", ['X'] = "06 40;46 00", ['Y'] = "06 23 46;23 20", ['Z'] = "06 46 00 40", ['?'] = "05 16 36 45 44 23 22;20 20", ['!'] = "26 22;20 20", ['.'] = "10 10", [','] = "11 00", ['\''] = "26 24"
    };

    public static float Width(string text, float size) => text.Length * size * 0.86f;

    /// <summary>Capital letters in one line, from their lower left corner. No two are quite alike.</summary>
    public InkPage Write(string text, Vector2 at, float size, float width, Color color, float tilt = 0f)
    {
        Vector2 across = Quaternion.Euler(0f, 0f, tilt) * Vector2.right, up = Quaternion.Euler(0f, 0f, tilt) * Vector2.up;
        for (int i = 0; i < text.Length; i++)
        {
            if (!LETTERS.TryGetValue(text[i], out string shape)) continue;
            Vector2 foot = at + across * (i * size * 0.86f) + up * Range(-0.04f, 0.04f) * size;
            float lean = Range(-0.05f, 0.09f), own = Range(0.93f, 1.05f);
            foreach (string pull in shape.Split(';'))
            {
                string[] stops = pull.Split(' ');
                var points = new Vector2[stops.Length];
                for (int j = 0; j < stops.Length; j++)
                {
                    float x = (stops[j][0] - '0') / 6f * own, y = (stops[j][1] - '0') / 6f * own;
                    points[j] = foot + (across * (x + y * lean) + up * y) * size;
                }
                Stroke(width, color, size * 0.018f, points);
            }
        }
        return this;
    }
    #endregion

    /// <summary>Saves a part of the sheet, or all of it, as a sprite.</summary>
    public void Save(string path, float from = 0f, float to = float.MaxValue)
    {
        int first = Mathf.RoundToInt(from * scale), last = Mathf.Min(high, to < float.MaxValue ? Mathf.RoundToInt(to * scale) : high);
        var texture = new Texture2D(wide, last - first, TextureFormat.RGBA32, false);
        var part = new Color[wide * (last - first)];
        System.Array.Copy(pixels, first * wide, part, 0, part.Length);
        texture.SetPixels(part);
        File.WriteAllBytes(path, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.maxTextureSize = 4096;
        importer.SaveAndReimport();
    }
}
