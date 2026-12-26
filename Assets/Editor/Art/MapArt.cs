using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

/// <summary>
/// Draws the hero's road map: a worn sheet with the printed road, and around it what somebody added by hand on the way. Also the
/// marks that RoadMap puts on it, and a picture of every vehicle.
/// </summary>
public static class MapArt
{
    private const string FOLDER = "Assets/Resources/UI/Map/";
    private const float SCALE = 0.8f; // Pixels for each unit.
    private static readonly Color PAPER = new Color(0.8f, 0.71f, 0.55f), INK = new Color(0.23f, 0.16f, 0.12f), RED = new Color(0.72f, 0.18f, 0.12f), PRINT = new Color(0.93f, 0.86f, 0.68f), FAINT = new Color(0.36f, 0.27f, 0.19f, 0.88f);

    private struct Sector
    {
        public int first, last;
        public string name;
        public Color wash;
        public Action<InkPage, Vector2, float>[] drawings;
    }

    // Names as in the biomes, short enough for a pen.
    private static readonly Sector[] SECTORS =
    {
        new Sector { first = 1, last = 5, name = "OUTSKIRTS", wash = new Color(0.62f, 0.7f, 0.42f), drawings = new Action<InkPage, Vector2, float>[] { House, Tree, GasStation, Field, Scarecrow, WaterTank, Wreck, Mailbox } },
        new Sector { first = 6, last = 10, name = "INDUSTRIAL", wash = new Color(0.86f, 0.62f, 0.36f), drawings = new Action<InkPage, Vector2, float>[] { Factory, Forklift, Chimney, Containers, Wagon, Tank, Crane, Wreck } },
        new Sector { first = 11, last = 15, name = "NIGHT SHIFT", wash = new Color(0.52f, 0.5f, 0.56f), drawings = new Action<InkPage, Vector2, float>[] { Pylon, Moon, Bus, Rails, Factory, Fire, Wagon, Containers, Crane } },
        new Sector { first = 16, last = 20, name = "CHECKPOINT ROW", wash = new Color(0.55f, 0.68f, 0.62f), drawings = new Action<InkPage, Vector2, float>[] { Tent, Helicopter, Wire, Tower, Ambulance, Barrier, Wreck, Suitcases } },
        new Sector { first = 21, last = 25, name = "THE WARDS", wash = new Color(0.56f, 0.66f, 0.7f), drawings = new Action<InkPage, Vector2, float>[] { Block, Statue, Hospital, Bed, Ambulance, Wire, Bus, Tent } },
        new Sector { first = 26, last = 30, name = "GROUND ZERO", wash = new Color(0.72f, 0.42f, 0.36f), drawings = new Action<InkPage, Vector2, float>[] { Ruin, Crater, DeadTree, Helicopter, Block, Graves, Wire, Statue } }
    };

    [MenuItem("The Last Mile/Art/Generate Road Map")]
    private static void Menu() => Debug.Log(Generate());

    public static string Generate()
    {
        Directory.CreateDirectory(FOLDER);
        AssetDatabase.Refresh();
        Sheet();
        Marks();
        Bests();
        int vehicles = Vehicles();
        AssetDatabase.SaveAssets();
        return vehicles + " vehicles";
    }

    // The sheet
    #region
    private static float Noise(float x, float y) => Mathf.PerlinNoise(x + 31.7f, y + 12.3f);

    // Old paper: uneven, stained, folded, with the height lines of the land printed on it.
    private static Color Paper(Vector2 at, float width, float height, Color wash)
    {
        float cloud = Noise(at.x * 0.0021f, at.y * 0.0021f) * 0.6f + Noise(at.x * 0.009f, at.y * 0.009f) * 0.4f, grain = Noise(at.x * 0.31f, at.y * 0.31f);
        Color color = Color.Lerp(PAPER, PAPER * wash * 1.42f, 0.24f) * (0.9f + cloud * 0.16f + grain * 0.05f);
        // Height lines.
        float land = (Noise(at.x * 0.0034f + 5f, at.y * 0.0034f) * 0.75f + Noise(at.x * 0.011f, at.y * 0.011f + 9f) * 0.25f) * 13f, line = Mathf.Abs(Mathf.Repeat(land, 1f) - 0.5f);
        color = Color.Lerp(color, new Color(0.55f, 0.4f, 0.25f), Mathf.Clamp01(1f - line * 26f) * 0.3f);
        // A printed grid, and folds that were opened a hundred times.
        if (Mathf.Repeat(at.x, 216f) < 1.6f || Mathf.Repeat(at.y, 216f) < 1.6f) color *= 0.93f;
        float Fold(float distance) => Mathf.Clamp01(1f - Mathf.Abs(distance) / 5f) * -0.2f + Mathf.Clamp01(1f - Mathf.Abs(distance - 7f) / 6f) * 0.12f;
        float crease = Fold(at.x - width * 0.5f + Noise(0f, at.y * 0.01f) * 6f) + Fold(Mathf.Repeat(at.y + 260f, 780f) - 390f + Noise(at.x * 0.01f, 3f) * 6f);
        color *= 1f + crease * (0.55f + grain * 0.6f);
        // Handled at the edges.
        float edge = Mathf.Min(at.x, width - at.x);
        color *= Mathf.Lerp(0.66f, 1f, Mathf.SmoothStep(0f, 1f, edge / 90f + cloud * 0.35f));
        color.a = 1f;
        return color;
    }

    private static Color Wash(float y)
    {
        // From one sector to the next over about a hundred units.
        Color wash = SECTORS[0].wash;
        for (int i = 1; i < SECTORS.Length; i++)
        {
            float border = (MapRoute.Stop(SECTORS[i].first - 1).y + MapRoute.Stop(SECTORS[i].first).y) * 0.5f;
            wash = Color.Lerp(wash, SECTORS[i].wash, Mathf.SmoothStep(0f, 1f, (y - border + 60f) / 120f));
        }
        return wash;
    }

    private static void Sheet()
    {
        var page = new InkPage(MapRoute.WIDTH, MapRoute.HEIGHT, SCALE, 41);
        page.Paper(at => Paper(at, MapRoute.WIDTH, MapRoute.HEIGHT, Wash(at.y)));
        foreach (Vector3 stain in new[] { new Vector3(850f, 1560f, 105f), new Vector3(190f, 3420f, 120f), new Vector3(820f, 5030f, 96f) }) page.Circle(stain, stain.z, 9f, new Color(0.36f, 0.2f, 0.1f, 0.2f), 1.7f).Circle(stain, stain.z * 0.94f, 4f, new Color(0.36f, 0.2f, 0.1f, 0.22f), 1.1f);

        // The road as it was printed: two edges, light in between, and a dashed middle.
        var road = Enumerable.Range(0, MapRoute.STAGES * 12 + 4).Select(i => MapRoute.Point(i / 12f)).ToList();
        Vector2[] whole = road.ToArray();
        page.Stroke(40f, INK * 1.35f, 0f, whole).Stroke(31f, PRINT, 0f, whole);
        for (int i = 0; i + 1 < road.Count; i += 2) page.Stroke(3f, new Color(0.62f, 0.5f, 0.34f), 0f, road[i], Vector2.Lerp(road[i], road[i + 1], 0.75f));

        // What must stay readable. Everything drawn keeps away from it.
        var taken = road.Select(point => new Vector3(point.x, point.y, 24f)).ToList();
        for (int i = 1; i <= MapRoute.STAGES; i++)
        {
            taken.Add(Around(MapRoute.Stop(i), CampaignRules.IsBossStage(i) ? 92f : 66f));
            taken.Add(Around(MapRoute.Stop(i) + new Vector2(92f, 58f), 84f)); // Where the vehicle stands.
        }
        for (float along = MapRoute.STAGES; along < MapRoute.STAGES + MapRoute.BEYOND + 1; along += 0.1f) taken.Add(Around(MapRoute.Point(along), 62f));
        Vector2 endless = RoadMap.EndlessAt;
        taken.Add(Around(endless, 165f));
        (Vector2 wayAt, Vector2 waySize) = RoadMap.EndlessWay;
        for (float x = -0.5f; x <= 0.5f; x += 0.1f) taken.Add(Around(wayAt + new Vector2(x * waySize.x, 20f), 90f));

        Home(page, new Vector2(MapRoute.WIDTH * 0.5f, 120f));
        taken.Add(Around(new Vector2(MapRoute.WIDTH * 0.5f, 110f), 230f));
        foreach (Sector sector in SECTORS) Name(page, sector, taken);
        EndlessPictures(endless, wayAt, waySize);
        Hint(page, taken, 5, "SOMETHING", "BIG HERE");
        Hint(page, taken, 15, "DON'T GO", "ALONE");
        Hint(page, taken, 25, "WHAT IS", "THAT THING?");
        Beyond(page, taken);
        Remarks(taken);

        // Then whatever stands along the road, as somebody saw it. The same thing at most twice in a sector.
        foreach (Sector sector in SECTORS)
        {
            var uses = new int[sector.drawings.Length];
            float from = MapRoute.Stop(sector.first).y - 110f, to = sector.last == MapRoute.STAGES ? MapRoute.HEIGHT - 60f : MapRoute.Stop(sector.last).y + 110f;
            int next = 0;
            for (float y = from; y < to; y += 58f)
            {
                for (int attempt = 0; attempt < 30; attempt++)
                {
                    float size = attempt < 16 ? page.Range(1.25f, 1.6f) : page.Range(0.85f, 1.1f), radius = 62f * size;
                    var at = new Vector2(page.Range(85f, MapRoute.WIDTH - 85f), y + page.Range(-40f, 40f));
                    if (taken.Any(other => (new Vector2(other.x, other.y) - at).magnitude < other.z + radius)) continue;
                    int pick = next++ % uses.Length;
                    if (uses[pick] >= 2) break;
                    uses[pick]++;
                    taken.Add(Around(at, radius));
                    sector.drawings[pick](page, at, size);
                    break;
                }
            }
        }
        for (int i = 0; i + 1 < MapRoute.CUTS.Length; i++) page.Save($"{FOLDER}Sheet_{i + 1}.png", MapRoute.CUTS[i], MapRoute.CUTS[i + 1]);
    }

    private static Vector3 Around(Vector2 at, float radius) => new Vector3(at.x, at.y, radius);

    // Where the most room is for a few words. Gives the lower left corner, and keeps the place free from then on.
    private static Vector2 Place(List<Vector3> taken, float wide, float high, float from, float to, float margin = 26f)
    {
        (Vector2 place, float room) = Search(taken, wide, high, from, to);
        if (room < 0f) Debug.LogWarning($"Road map: a note at {place} has {room:0} units too little room.");
        for (float x = 0f; x <= wide; x += 40f) for (float y = 0f; y <= high; y += 40f) taken.Add(Around(place + new Vector2(x, y), margin));
        return place;
    }

    private static (Vector2 place, float room) Search(List<Vector3> taken, float wide, float high, float from, float to)
    {
        float best = float.MinValue;
        Vector2 place = Vector2.zero;
        for (float y = from; y <= to; y += 14f)
        {
            for (float x = 92f; x <= MapRoute.WIDTH - 84f - wide; x += 14f) // The results tear off a strip at both sides.
            {
                float room = 150f; // More than that is no better.
                foreach (Vector3 other in taken)
                {
                    // From the nearest point of the box.
                    var near = new Vector2(Mathf.Clamp(other.x, x, x + wide), Mathf.Clamp(other.y, y, y + high));
                    room = Mathf.Min(room, (new Vector2(other.x, other.y) - near).magnitude - other.z);
                }
                room -= Mathf.Abs(y + high * 0.5f - (from + to) * 0.5f) * 0.08f; // Close to what it is about.
                if (room <= best) continue;
                best = room;
                place = new Vector2(x, y);
            }
        }
        return (place, best);
    }

    // The largest writing that fits. The least is 80 percent.
    private static float Fitting(List<Vector3> taken, float size, System.Func<float, Vector2> measure, float from, float to)
    {
        float least = size * 0.8f;
        for (; size > least; size -= 2f)
        {
            Vector2 box = measure(size);
            if (Search(taken, box.x, box.y, from, to).room >= 0f) break;
        }
        return Mathf.Max(size, least);
    }

    private static void Name(InkPage page, Sector sector, List<Vector3> taken)
    {
        float first = MapRoute.Stop(sector.first).y, size = Fitting(taken, 50f, of => new Vector2(InkPage.Width(sector.name, of), of), first - 110f, first + 260f), wide = InkPage.Width(sector.name, size);
        Vector2 place = Place(taken, wide, size, first - 110f, first + 260f, 46f);
        page.Write(sector.name, place, size, 6.5f, RED * 0.9f, 1.5f);
        page.Stroke(4.5f, RED * 0.9f, 3f, place + new Vector2(-8f, -17f), place + new Vector2(wide * 0.94f, -10f));
    }

    // A few words and an arrow to a boss.
    private static void Hint(InkPage page, List<Vector3> taken, int stage, params string[] lines)
    {
        const float SIZE = 32f, LINE = 45f;
        float wide = lines.Max(line => InkPage.Width(line, SIZE)), high = lines.Length * LINE;
        Vector2 stop = MapRoute.Stop(stage), place = Place(taken, wide, high, stop.y - 190f, stop.y + 150f);
        for (int i = 0; i < lines.Length; i++) page.Write(lines[i], place + new Vector2(i * 9f, high - (i + 1) * LINE + 8f), SIZE, 5f, RED, 2f);
        var from = new Vector2(Mathf.Clamp(stop.x, place.x - 14f, place.x + wide + 10f), Mathf.Clamp(stop.y, place.y - 6f, place.y + high + 6f));
        Vector2 way = (stop - from).normalized, to = stop - way * 92f, side = new Vector2(-way.y, way.x);
        page.Stroke(5f, RED, 1f, from, Vector2.Lerp(from, to, 0.5f) + side * 16f, to);
        for (float share = 0f; share <= 1f; share += 0.125f) taken.Add(Around(Vector2.Lerp(from, to, share), 24f)); // No drawing under the arrow.
        page.Stroke(5f, RED, 0f, to - way * 22f + side * 15f, to, to - way * 24f - side * 9f);
    }

    // The road goes on, but nobody can drive there yet.
    private static void Beyond(InkPage page, List<Vector3> taken)
    {
        const float FROM = 0.34f, PIECE = 0.13f;
        int last = MapRoute.STAGES;
        for (float along = last + FROM; along < last + MapRoute.BEYOND + 0.9f; along += PIECE)
        {
            float broken = Mathf.InverseLerp(last + FROM, last + 1.6f, along);
            if (page.Range(0f, 1f) < broken * 0.14f) continue;
            var off = new Vector2(page.Range(-1f, 1f), page.Range(-1f, 1f)) * (4f + broken * 17f);
            Vector2 a = MapRoute.Point(along) + off, b = MapRoute.Point(along + PIECE * Mathf.Lerp(1f, 0.62f, broken)) + off + new Vector2(page.Range(-9f, 9f), page.Range(-4f, 4f)) * broken;
            Vector2 way = (b - a).normalized, side = new Vector2(-way.y, way.x), middle = (a + b) * 0.5f;
            // A slab with torn ends.
            float tear = 3f + broken * 12f;
            Vector2[] slab = { a - side * 19f + way * page.Range(-tear, tear), a - side * 4f + way * page.Range(-tear, tear), a + side * 8f + way * page.Range(-tear, tear), a + side * 19f + way * page.Range(-tear, tear), b + side * 19f + way * page.Range(-tear, tear), b + side * 6f + way * page.Range(-tear, tear), b - side * 7f + way * page.Range(-tear, tear), b - side * 19f + way * page.Range(-tear, tear) };
            page.Fill(PRINT * 0.94f, slab).Stroke(4.5f, INK * 1.35f, 0.5f, slab.Append(slab[0]).ToArray());
            page.Stroke(3.5f, INK, 2f, middle - side * 17f + way * 5f, middle - side * 4f - way * 4f, middle + side * 6f + way * 5f, middle + side * 17f - way * 3f);
        }
        for (int i = 1; i <= MapRoute.BEYOND; i++)
        {
            Vector2 stop = MapRoute.Stop(last + i);
            page.Disc(stop, 41f, new Color(0.93f, 0.87f, 0.72f)).Circle(stop, 42f, 6f, INK, 1.2f).Write("?", stop + new Vector2(-18f, -26f), 54f, 7f, INK);
            taken.Add(Around(stop, 66f));
        }
        // Somebody was angry about it.
        for (int pass = 0; pass < 2; pass++)
        {
            var scribble = new List<Vector2>();
            for (int i = 0; i <= 15; i++)
            {
                Vector2 at = MapRoute.Point(last + 0.52f + pass * 1.02f + i * 0.021f);
                scribble.Add(at + new Vector2((i % 2 == 0 ? -1f : 1f) * page.Range(52f, 80f), page.Range(-12f, 12f)));
            }
            page.Stroke(7f, new Color(RED.r, RED.g, RED.b, 0.85f), 3f, scribble.ToArray());
        }
        float low = MapRoute.Stop(last).y + 60f, top = MapRoute.Stop(last + 2).y + 60f;
        const float BIG = 52f, SMALL = 34f;
        Vector2 place = Place(taken, Mathf.Max(InkPage.Width("ROAD'S OUT.", BIG), InkPage.Width("WE NEED MORE", SMALL)), 250f, low, top);
        page.Write("ROAD'S OUT.", place + new Vector2(0f, 194f), BIG, 7.5f, RED, 2.5f).Write("FOR NOW.", place + new Vector2(18f, 120f), BIG, 7.5f, RED, 2.5f);
        page.Write("WE NEED MORE", place + new Vector2(10f, 50f), SMALL, 5.5f, INK, 1.5f).Write("RUNS FIRST", place + new Vector2(22f, 2f), SMALL, 5.5f, INK, 1.5f);
    }

    // The loop with its name, and the way to it with a question. RoadMap shows the second one when it is open.
    private static void EndlessPictures(Vector2 loop, Vector2 wayAt, Vector2 waySize)
    {
        Vector2 size = RoadMap.ENDLESS_SIZE;
        var mark = new InkPage(size.x, size.y, RoadMap.NOTE_PIXELS, 12);
        Endless(mark, size * 0.5f);
        mark.Save(FOLDER + "EndlessLoop.png");

        var purple = new Color(0.37f, 0.18f, 0.62f);
        var way = new InkPage(waySize.x, waySize.y, RoadMap.NOTE_PIXELS, 13);
        bool isLeft = loop.x < wayAt.x;
        float near = isLeft ? 118f : waySize.x - 118f, far = isLeft ? waySize.x - 26f : 26f;
        for (int i = 0; i < 11; i++)
        {
            if (i % 2 == 1) continue;
            Vector2 At(float share) => new Vector2(Mathf.Lerp(far, near, share), 84f + Mathf.Sin(share * 5f) * 11f);
            way.Stroke(7f, purple, 1f, At(i / 11f), At((i + 1f) / 11f));
        }
        var tip = new Vector2(near, 84f + Mathf.Sin(5f) * 11f);
        float back = isLeft ? 1f : -1f;
        way.Stroke(7f, purple, 0f, tip + new Vector2(back * 20f, 18f), tip, tip + new Vector2(back * 24f, -13f));
        float left = Mathf.Lerp(near, far, 0.5f) - InkPage.Width("WHERE DOES", 30f) * 0.5f;
        way.Write("WHERE DOES", new Vector2(left, 168f), 30f, 4.8f, purple, 2f).Write("THIS LEAD?", new Vector2(left + 8f, 124f), 30f, 4.8f, purple, 2f);
        way.Save(FOLDER + "EndlessWay.png");
    }

    // One small picture for each, because they only show once their stage is cleared.
    private static void Remarks(List<Vector3> taken)
    {
        const string PATH = "Assets/Resources/CampaignRemarks.asset";
        const float SIZE = 34f, PAD = 12f;
        var list = AssetDatabase.LoadAssetAtPath<CampaignRemarks>(PATH);
        if (list == null)
        {
            // The first draft. From then on the texts belong to whoever edits them.
            list = ScriptableObject.CreateInstance<CampaignRemarks>();
            CampaignRemarks.Remark Draft(int stage, string text) => new CampaignRemarks.Remark { stage = stage, text = text };
            list.remarks = new[]
            {
                Draft(2, "Still alive."), Draft(5, "Finally!"), Draft(7, "Fuel smells\nlike hope."), Draft(10, "That was close."), Draft(12, "Who turns off\nthe lights?"), Draft(15, "Never again."),
                Draft(18, "Empty tents.\nAll of them."), Draft(20, "We did that?!"), Draft(22, "Don't look\ninside."), Draft(25, "Sleep. Please."), Draft(28, "Almost there."), Draft(30, "We made it.")
            };
            AssetDatabase.CreateAsset(list, PATH);
        }
        var pen = new Color(0.13f, 0.2f, 0.42f);
        for (int i = 0; i < list.remarks.Length; i++)
        {
            CampaignRemarks.Remark remark = list.remarks[i];
            string[] lines = remark.text.ToUpperInvariant().Split('\n');
            Vector2 Box(float size) => new Vector2(lines.Max(line => InkPage.Width(line, size)) + 2f * PAD, lines.Length * size * 1.38f + 2f * PAD);
            Vector2 stop = MapRoute.Stop(remark.stage);
            float pick = Fitting(taken, SIZE, Box, stop.y - 135f, stop.y + 190f), wide = Box(pick).x, high = Box(pick).y;
            Vector2 place = Place(taken, wide, high, stop.y - 135f, stop.y + 190f, 20f);
            var note = new InkPage(wide, high, RoadMap.NOTE_PIXELS, 200 + remark.stage);
            for (int line = 0; line < lines.Length; line++) note.Write(lines[line].Trim(), new Vector2(PAD + line * 8f, high - PAD - (line + 1) * pick * 1.38f + 9f), pick, 5.2f, pen, 1.2f);
            string picture = $"{FOLDER}Remark_{remark.stage}.png";
            note.Save(picture);
            remark.at = place + new Vector2(wide, high) * 0.5f;
            remark.note = AssetDatabase.LoadAssetAtPath<Sprite>(picture);
            list.remarks[i] = remark;
        }
        EditorUtility.SetDirty(list);
    }
    #endregion

    // Drawings, each about 120 units large around its middle
    #region
    private static Vector2 V(float x, float y) => new Vector2(x, y);

    private static void Lines(InkPage page, Vector2 at, float size, float width, params string[] pulls)
    {
        // "x,y x,y" is one pull of the pen.
        foreach (string pull in pulls) page.Stroke(width, FAINT, 1.6f, pull.Split(' ').Select(point => at + size * V(float.Parse(point.Split(',')[0]), float.Parse(point.Split(',')[1]))).ToArray());
    }

    private static void House(InkPage page, Vector2 at, float size)
    {
        page.Fill(new Color(INK.r, INK.g, INK.b, 0.12f), at + size * V(-46, 6), at + size * V(0, 42), at + size * V(46, 6));
        Lines(page, at, size, 4f, "-36,-34 -36,8 36,8 36,-34 -36,-34", "-48,4 0,42 48,4", "-8,-34 -8,-10 8,-10 8,-34", "16,-14 28,-14 28,-2 16,-2 16,-14", "22,26 22,46 32,46 32,18");
    }

    private static void Tree(InkPage page, Vector2 at, float size)
    {
        foreach (Vector2 tree in new[] { V(-26, -6), V(22, 8), V(2, -26) })
        {
            Vector2 foot = at + size * tree;
            page.Stroke(4f, FAINT, 1f, foot + size * V(0, -22), foot + size * V(0, -4)).Circle(foot + size * V(0, 10), 16f * size, 4f, FAINT, 1.1f);
        }
    }

    private static void Field(InkPage page, Vector2 at, float size)
    {
        for (int i = 0; i < 6; i++) page.Stroke(3.5f, FAINT, 2.5f, at + size * V(-52 + i * 6, -30 + i * 12), at + size * V(40 + i * 5, -36 + i * 12));
        Lines(page, at, size, 4f, "-10,-10 -10,26", "-26,14 6,14");
    }

    private static void WaterTank(InkPage page, Vector2 at, float size) => Lines(page, at, size, 4f, "-24,-42 -18,4", "24,-42 18,4", "-22,-20 21,-4", "22,-20 -21,-4", "-28,4 28,4 28,34 -28,34 -28,4", "-28,34 0,48 28,34");

    private static void Wreck(InkPage page, Vector2 at, float size)
    {
        Lines(page, at, size, 4f, "-46,-12 -44,8 -24,10 -12,26 16,26 28,10 46,6 46,-12 -46,-12", "-10,24 -8,10 24,10", "30,10 40,30");
        page.Circle(at + size * V(-26, -14), 10f * size, 4f, FAINT).Circle(at + size * V(28, -14), 10f * size, 4f, FAINT);
    }

    private static void Factory(InkPage page, Vector2 at, float size)
    {
        page.Fill(new Color(INK.r, INK.g, INK.b, 0.14f), at + size * V(-52, -34), at + size * V(-52, 6), at + size * V(52, 6), at + size * V(52, -34));
        Lines(page, at, size, 4f, "-52,-34 -52,24 -26,6 -26,24 0,6 0,24 26,6 26,24 52,6 52,-34 -52,-34", "-40,-34 -40,-14 -22,-14 -22,-34", "0,-10 14,-10", "24,-10 38,-10", "36,16 36,50 46,50 46,10");
        Smoke(page, at + size * V(41, 56), size);
    }

    private static void Smoke(InkPage page, Vector2 at, float size) => page.Stroke(4f, FAINT, 4f, at, at + size * V(8, 10), at + size * V(0, 20), at + size * V(12, 30), at + size * V(26, 32));

    private static void Chimney(InkPage page, Vector2 at, float size)
    {
        Lines(page, at, size, 4f, "-26,-44 -20,30 -8,30 -4,-44", "-23,8 -7,8", "8,-44 12,14 24,14 28,-44", "-34,-44 40,-44");
        Smoke(page, at + size * V(-14, 34), size);
    }

    private static void Containers(InkPage page, Vector2 at, float size)
    {
        page.Fill(new Color(RED.r, RED.g, RED.b, 0.14f), at + size * V(-50, -30), at + size * V(-50, -4), at + size * V(20, -4), at + size * V(20, -30));
        Lines(page, at, size, 4f, "-50,-30 20,-30 20,-4 -50,-4 -50,-30", "-30,-4 44,-4 44,22 -30,22 -30,-4", "-36,-30 -36,-4", "-20,-30 -20,-4", "-4,-30 -4,-4", "-14,-4 -14,22", "4,-4 4,22", "24,-4 24,22");
    }

    private static void Tank(InkPage page, Vector2 at, float size)
    {
        foreach (float x in new[] { -28f, 26f })
        {
            Lines(page, at + size * V(x, 0), size, 4f, "-22,-30 -22,18", "22,-30 22,18");
            page.Circle(at + size * V(x, 18), 22f * size, 4f, FAINT, 1.05f, 0.38f).Stroke(4f, FAINT, 1f, at + size * V(x - 22, -30), at + size * V(x, -38), at + size * V(x + 22, -30));
        }
    }

    private static void Crane(InkPage page, Vector2 at, float size) => Lines(page, at, size, 4f, "-20,-46 -20,44", "-8,-46 -8,44", "-20,-46 -8,-28 -20,-10 -8,8 -20,26 -8,44", "-42,36 52,36", "-14,54 -42,36", "-14,54 52,36", "38,36 38,4", "30,4 46,4 46,-8 30,-8 30,4");

    private static void Rails(InkPage page, Vector2 at, float size)
    {
        for (int i = 0; i < 9; i++) page.Stroke(3.5f, FAINT, 1f, at + size * V(-56 + i * 13, -26 + i * 5), at + size * V(-50 + i * 13, 0 + i * 5));
        Lines(page, at, size, 4f, "-60,-20 58,28", "-56,-6 60,42");
    }

    private static void Moon(InkPage page, Vector2 at, float size)
    {
        page.Circle(at, 26f * size, 4f, FAINT);
        for (int i = 0; i < 7; i++) page.Stroke(3f, FAINT, 1f, at + size * V(4 + i * 3, -22 + i * 6), at + size * V(18, -14 + i * 6));
        foreach (Vector2 star in new[] { V(-44, 20), V(40, 34), V(-34, -30) }) page.Stroke(3f, FAINT, 0f, at + size * (star - V(6, 0)), at + size * (star + V(6, 0))).Stroke(3f, FAINT, 0f, at + size * (star - V(0, 6)), at + size * (star + V(0, 6)));
    }

    private static void Tent(InkPage page, Vector2 at, float size)
    {
        page.Fill(new Color(0.2f, 0.42f, 0.4f, 0.16f), at + size * V(-48, -32), at + size * V(0, 34), at + size * V(48, -32));
        Lines(page, at, size, 4f, "-48,-32 0,34 48,-32 -48,-32", "0,34 0,44", "-12,-32 0,-4 12,-32");
        page.Stroke(6f, RED, 1f, at + size * V(-8, 10), at + size * V(8, 10)).Stroke(6f, RED, 1f, at + size * V(0, 2), at + size * V(0, 18));
    }

    private static void Wire(InkPage page, Vector2 at, float size)
    {
        var coil = Enumerable.Range(0, 60).Select(i => at + size * V(-56 + i * 1.9f, 6) + size * 13f * V(Mathf.Cos(i * 0.62f), Mathf.Sin(i * 0.62f))).ToArray();
        page.Stroke(3.5f, FAINT, 0f, coil);
        Lines(page, at, size, 4f, "-50,-30 -50,10", "0,-30 0,10", "50,-30 50,10", "-56,-20 56,-20");
    }

    private static void Tower(InkPage page, Vector2 at, float size)
    {
        Lines(page, at, size, 4f, "-22,-46 -4,30", "22,-46 4,30", "-18,-28 14,-14", "18,-28 -13,-10", "-10,4 8,14", "0,30 0,46");
        for (int side = -1; side <= 1; side += 2) for (int i = 1; i < 3; i++) page.Stroke(3.5f, FAINT, 1f, at + size * V(side * (6 + i * 9), 34), at + size * V(side * (11 + i * 9), 44), at + size * V(side * (6 + i * 9), 54));
    }

    private static void Block(InkPage page, Vector2 at, float size)
    {
        page.Fill(new Color(INK.r, INK.g, INK.b, 0.13f), at + size * V(-6, -40), at + size * V(-6, 44), at + size * V(42, 44), at + size * V(42, -40));
        Lines(page, at, size, 4f, "-44,-40 -44,20 -6,20 -6,-40 -44,-40", "-6,-40 -6,44 42,44 42,-40 -6,-40");
        for (int i = 0; i < 9; i++) page.Stroke(5f, FAINT, 0f, at + size * V(4 + i % 3 * 13, -24 + i / 3 * 21), at + size * V(10 + i % 3 * 13, -24 + i / 3 * 21));
        for (int i = 0; i < 4; i++) page.Stroke(5f, FAINT, 0f, at + size * V(-36 + i % 2 * 15, -22 + i / 2 * 21), at + size * V(-30 + i % 2 * 15, -22 + i / 2 * 21));
    }

    private static void Hospital(InkPage page, Vector2 at, float size)
    {
        Lines(page, at, size, 4f, "-54,-36 -54,14 -20,14 -20,38 20,38 20,14 54,14 54,-36 -54,-36", "-8,-36 -8,-16 8,-16 8,-36", "-44,-6 -30,-6", "30,-6 44,-6", "-44,-20 -30,-20", "30,-20 44,-20");
        page.Stroke(8f, RED, 1f, at + size * V(-11, 20), at + size * V(11, 20)).Stroke(8f, RED, 1f, at + size * V(0, 9), at + size * V(0, 31));
    }

    private static void Ruin(InkPage page, Vector2 at, float size) => Lines(page, at, size, 4f, "-48,-38 -48,26 -36,14 -28,34 -16,2 -4,12 -4,-38", "4,-38 4,6 14,-4 22,20 34,-10 46,2 46,-38", "-56,-38 56,-38", "-38,-12 -28,-12", "-38,-26 -28,-26", "16,-22 26,-22", "-14,-50 -2,-46 6,-52");

    private static void Crater(InkPage page, Vector2 at, float size)
    {
        page.Circle(at, 48f * size, 4f, FAINT, 1.1f, 0.5f).Circle(at + size * V(2, -3), 30f * size, 4f, FAINT, 1.1f, 0.45f).Circle(at + size * V(3, -6), 13f * size, 4f, RED, 1.4f, 0.45f);
        for (int i = 0; i < 9; i++)
        {
            float angle = i * 0.7f;
            Vector2 way = V(Mathf.Cos(angle), Mathf.Sin(angle) * 0.55f);
            page.Stroke(3.5f, FAINT, 1f, at + way * 54f * size, at + way * page.Range(62f, 74f) * size);
        }
    }

    private static void Scarecrow(InkPage page, Vector2 at, float size)
    {
        Lines(page, at, size, 4f, "0,-46 0,22", "-34,8 34,8", "-14,8 -18,-20 18,-20 14,8", "-34,8 -40,-4", "34,8 40,-4", "-20,38 20,38", "-10,38 -6,54 6,54 10,38");
        page.Circle(at + size * V(0, 30), 10f * size, 4f, FAINT);
    }

    private static void GasStation(InkPage page, Vector2 at, float size)
    {
        page.Fill(new Color(RED.r, RED.g, RED.b, 0.16f), at + size * V(-52, 16), at + size * V(-52, 30), at + size * V(40, 30), at + size * V(40, 16));
        Lines(page, at, size, 4f, "-52,16 40,16 40,30 -52,30 -52,16", "-38,16 -38,-34", "26,16 26,-34", "-58,-34 56,-34", "-18,-34 -18,-6 -4,-6 -4,-34", "-4,-12 6,-14 6,-26", "50,-34 50,44", "40,44 60,44 60,26 40,26");
    }

    private static void Mailbox(InkPage page, Vector2 at, float size) => Lines(page, at, size, 4f, "-6,-44 -6,0", "4,-44 4,0", "-30,0 30,0 30,20 20,30 -20,30 -30,20 -30,0", "18,30 18,46 32,46 32,38 18,38", "-22,12 -4,12");

    private static void Forklift(InkPage page, Vector2 at, float size)
    {
        Lines(page, at, size, 4f, "-40,-22 -40,4 -14,4 -14,32 14,32 20,-22 -40,-22", "26,-28 26,42", "32,-28 32,42", "32,-24 58,-24", "36,-20 36,2 56,2 56,-20", "-14,4 14,4");
        page.Circle(at + size * V(-28, -26), 10f * size, 4f, FAINT).Circle(at + size * V(10, -26), 10f * size, 4f, FAINT);
    }

    private static void Wagon(InkPage page, Vector2 at, float size)
    {
        Lines(page, at, size, 4f, "-52,-14 -52,22 52,22 52,-14 -52,-14", "-14,-14 -14,22", "14,-14 14,22", "-14,22 14,-14", "-60,-34 60,-34", "-52,22 -46,30 46,30 52,22", "52,-8 62,-8");
        foreach (float x in new[] { -36f, -18f, 18f, 36f }) page.Circle(at + size * V(x, -23), 8f * size, 4f, FAINT);
    }

    private static void Pylon(InkPage page, Vector2 at, float size) => Lines(page, at, size, 4f, "-24,-50 -6,20 -4,50 4,50 6,20 24,-50", "-19,-30 14,-10", "19,-30 -14,-10", "-10,4 7,18", "-36,20 36,20", "-28,36 28,36", "-36,20 -36,12", "36,20 36,12", "36,14 62,2", "-36,14 -62,2");

    private static void Bus(InkPage page, Vector2 at, float size)
    {
        page.Fill(new Color(INK.r, INK.g, INK.b, 0.2f), at + size * V(-54, -18), at + size * V(-54, 22), at + size * V(54, 22), at + size * V(54, -18));
        Lines(page, at, size, 4f, "-54,-18 -54,22 48,24 54,-18 -54,-18", "-46,4 -46,16 -30,14 -30,4 -46,4", "-22,4 -20,16 -6,16 -8,4 -22,4", "2,4 2,14 16,16 16,4 2,4", "26,4 28,16 42,16 42,4 26,4");
        page.Circle(at + size * V(-32, -21), 9f * size, 4f, FAINT).Circle(at + size * V(32, -21), 9f * size, 4f, FAINT);
        Smoke(page, at + size * V(-12, 28), size);
    }

    private static void Fire(InkPage page, Vector2 at, float size)
    {
        Lines(page, at, size, 4f, "-20,-44 -20,-8 20,-8 20,-44 -20,-44", "-20,-20 20,-20", "-20,-32 20,-32");
        page.Stroke(5f, RED, 1.5f, at + size * V(-16, -6), at + size * V(-20, 14), at + size * V(-8, 6), at + size * V(-2, 36), at + size * V(8, 8), at + size * V(18, 18), at + size * V(15, -6));
    }

    private static void Helicopter(InkPage page, Vector2 at, float size)
    {
        Lines(page, at, size, 4f, "-36,-10 -30,14 4,18 20,4 14,-14 -22,-18 -36,-10", "18,4 60,14 62,28", "54,22 68,18", "-6,18 -4,28", "-54,34 44,22", "-28,-30 18,-28", "-18,-18 -20,-30", "6,-16 8,-28", "-30,8 -14,10 -12,-6 -32,-8");
        page.Stroke(6f, RED, 1f, at + size * V(-6, 0), at + size * V(8, 1)).Stroke(6f, RED, 1f, at + size * V(1, -6), at + size * V(1, 8));
    }

    private static void Ambulance(InkPage page, Vector2 at, float size)
    {
        Lines(page, at, size, 4f, "-50,-18 -50,24 14,24 14,-18", "14,12 32,10 46,-4 46,-18 -50,-18", "18,8 30,6 38,-4 18,-4 18,8", "-24,24 -24,32 -10,32 -10,24");
        page.Circle(at + size * V(-30, -20), 10f * size, 4f, FAINT).Circle(at + size * V(28, -20), 10f * size, 4f, FAINT);
        page.Stroke(7f, RED, 1f, at + size * V(-28, 4), at + size * V(-8, 4)).Stroke(7f, RED, 1f, at + size * V(-18, -6), at + size * V(-18, 14));
    }

    private static void Barrier(InkPage page, Vector2 at, float size)
    {
        for (int i = 0; i < 5; i++) page.Stroke(7f, new Color(RED.r, RED.g, RED.b, 0.7f), 1f, at + size * V(-46 + i * 20, 0), at + size * V(-34 + i * 20, 18));
        Lines(page, at, size, 4f, "-54,0 54,0 54,18 -54,18 -54,0", "-38,0 -46,-32", "-38,0 -28,-32", "38,0 28,-32", "38,0 46,-32");
    }

    private static void Suitcases(InkPage page, Vector2 at, float size) => Lines(page, at, size, 4f, "-46,-30 -46,4 -6,4 -6,-30 -46,-30", "-34,4 -34,12 -18,12 -18,4", "-46,-12 -6,-12", "2,-34 10,-6 46,-16 38,-44 2,-34", "18,-10 22,-2 32,-4 32,-12", "-26,22 -20,40 10,32 4,14 -26,22");

    private static void Statue(InkPage page, Vector2 at, float size)
    {
        Lines(page, at, size, 4f, "-28,-46 28,-46 28,-26 -28,-26 -28,-46", "-14,-26 -10,18 10,18 14,-26", "10,14 30,34", "-10,14 -22,-4 -14,-10", "-20,-36 20,-36", "4,-26 -2,-8 6,2 0,16", "34,-46 44,-40 40,-32");
        page.Circle(at + size * V(1, 29), 10f * size, 4f, FAINT);
    }

    private static void Bed(InkPage page, Vector2 at, float size)
    {
        page.Fill(new Color(0.2f, 0.42f, 0.4f, 0.18f), at + size * V(-16, -8), at + size * V(-16, 6), at + size * V(46, 2), at + size * V(46, -10));
        Lines(page, at, size, 4f, "-48,-32 -48,24", "50,-32 50,8", "-48,-10 50,-12", "-46,-2 -44,10 -20,10 -18,-2", "-16,6 46,2 48,-10", "-58,-30 -58,46 -46,46", "-46,46 -46,34 -38,34 -38,46 -46,46");
    }

    private static void DeadTree(InkPage page, Vector2 at, float size) => Lines(page, at, size, 4f, "-6,-48 -2,-6 -14,18 -30,30", "6,-48 4,-4 16,16 14,42", "-2,-6 4,-4", "-14,18 -12,40", "16,16 34,24", "14,30 26,42", "-22,24 -36,18", "-22,-48 24,-48");

    private static void Graves(InkPage page, Vector2 at, float size)
    {
        foreach (Vector2 foot in new[] { V(-34, -26), V(0, -34), V(34, -24) })
        {
            Vector2 a = at + size * foot;
            page.Stroke(5f, FAINT, 1f, a, a + size * V(2, 46)).Stroke(5f, FAINT, 1f, a + size * V(-13, 30), a + size * V(15, 32)).Stroke(4f, FAINT, 3f, a + size * V(-18, -4), a + size * V(18, -3));
        }
        page.Circle(at + size * V(2, 18), 11f * size, 4f, FAINT, 0.5f);
    }

    // Sanctuary, at the lower end: a gate, a house, and the word that matters.
    private static void Home(InkPage page, Vector2 at)
    {
        page.Fill(new Color(0.96f, 0.72f, 0.24f, 0.75f), at + V(-46, -52), at + V(-46, 40), at + V(46, 40), at + V(46, -52)).Fill(new Color(INK.r, INK.g, INK.b, 0.16f), at + V(-150, -52), at + V(-150, 14), at + V(-46, 14), at + V(-46, -52)).Fill(new Color(INK.r, INK.g, INK.b, 0.16f), at + V(46, -52), at + V(46, 14), at + V(150, 14), at + V(150, -52));
        foreach (Vector2[] line in new[] { new[] { V(-150, -52), V(-150, 14), V(-46, 14), V(-46, -52) }, new[] { V(46, -52), V(46, 14), V(150, 14), V(150, -52) }, new[] { V(-46, 14), V(-46, 40), V(46, 40), V(46, 14) }, new[] { V(-128, 14), V(-96, 46), V(-64, 14) }, new[] { V(66, 14), V(98, 46), V(130, 14) } }) page.Stroke(5.5f, INK, 2f, line.Select(point => at + point).ToArray());
        page.Write("HOME", at + V(-370, -30), 62f, 9f, RED, 3f).Stroke(5f, RED, 4f, at + V(-376, -48), at + V(-164, -38));
        // A heart would be too much. An arrow is enough.
        page.Stroke(6f, RED, 4f, at + V(196, -8), at + V(262, 16), at + V(330, 4)).Stroke(6f, RED, 1f, at + V(216, 14), at + V(194, -8), at + V(222, -26));
    }

    // Its loop comes back to where it began.
    private static void Endless(InkPage page, Vector2 at)
    {
        var purple = new Color(0.37f, 0.18f, 0.62f);
        var loop = Enumerable.Range(0, 41).Select(i => { float angle = i / 40f * Mathf.PI * 2f; return at + V(Mathf.Sin(angle) * 92f, 24f + Mathf.Sin(angle) * Mathf.Cos(angle) * 74f); }).ToArray();
        page.Stroke(9f, purple, 2f, loop);
        page.Write("ENDLESS", at + V(-InkPage.Width("ENDLESS", 42f) * 0.5f, -66f), 42f, 6.5f, purple, 1f);
    }
    #endregion

    // What RoadMap puts on it
    #region
    private static void Marks()
    {
        const float SIZE = 160f;
        Vector2 middle = Vector2.one * SIZE * 0.5f;
        InkPage New(int seed) => new InkPage(SIZE, SIZE, 1f, seed);
        New(3).Disc(middle, 64f, Color.white).Circle(middle, 64f, 7f, INK, 1.1f).Save(FOLDER + "Stop.png");
        New(4).Disc(middle, 56f, Color.white).Circle(middle, 57f, 6f, INK, 1.1f).Circle(middle, 69f, 9f, RED, 2.1f).Save(FOLDER + "Boss.png");
        New(5).Circle(middle, 70f, 6f, Color.white, 2.2f).Save(FOLDER + "Mark.png");
        // Two hasty loops, each a picture of its own, so they can be drawn one after the other. The hand runs clockwise, and no
        // end meets its beginning.
        for (int loop = 0; loop < 2; loop++)
        {
            var points = new Vector2[34];
            for (int i = 0; i < points.Length; i++)
            {
                float share = i / (points.Length - 1f), angle = (loop == 0 ? 90f : -90f) - 3f - share * (loop == 0 ? 351f : 338f);
                float reach = (loop == 0 ? Mathf.Lerp(61f, 73f, share) : Mathf.Lerp(74f, 63f, share)) + Mathf.Sin(share * 9f + loop * 2f) * 2.4f;
                points[i] = middle + (loop == 0 ? V(-1.5f, 1f) : V(2f, -1.5f)) + new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad) * reach, Mathf.Sin(angle * Mathf.Deg2Rad) * reach * (loop == 0 ? 0.95f : 1f));
            }
            New(20 + loop).Stroke(loop == 0 ? 7.5f : 6f, Color.white, 2.2f, points).Save($"{FOLDER}Loop{loop + 1}.png");
        }
        Color pencil = RED;
        New(6).Stroke(13f, pencil, 3f, V(24, 30), V(76, 84), V(138, 134)).Stroke(13f, pencil, 3f, V(28, 132), V(82, 78), V(134, 24)).Save(FOLDER + "Cross.png");
        // For the stages without a vehicle: a pin.
        New(7).Stroke(7f, new Color(0.3f, 0.3f, 0.33f), 0f, V(70, 16), V(88, 72)).Disc(V(94, 98), 34f, INK).Disc(V(94, 98), 29f, new Color(0.86f, 0.24f, 0.16f)).Disc(V(84, 108), 9f, new Color(1f, 0.7f, 0.6f)).Save(FOLDER + "Pin.png");

        var veil = new InkPage(16f, 512f, 1f, 8);
        veil.Paper(at => new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 1f, at.y / 40f)));
        veil.Save(FOLDER + "Veil.png");
    }

    // A torn corner of the same map, with a loop on it, for the best Endless runs.
    private static void Bests()
    {
        const float WIDE = 900f, HIGH = 1000f;
        var page = new InkPage(WIDE, HIGH, SCALE, 77);
        page.Paper(at =>
        {
            Color color = Paper(at + new Vector2(700f, 2100f), 4000f, 4000f, new Color(0.6f, 0.56f, 0.68f));
            float torn = Mathf.Min(Mathf.Min(at.x, WIDE - at.x), Mathf.Min(at.y, HIGH - at.y)) - 14f - Noise(at.x * 0.03f, at.y * 0.03f) * 20f - Noise(at.x * 0.14f, at.y * 0.14f) * 7f;
            if (torn < 7f) color = Color.Lerp(new Color(0.93f, 0.87f, 0.75f), color, torn / 7f);
            color.a = Mathf.Clamp01(torn + 0.5f);
            return color;
        });
        // The road that never ends.
        var loop = Enumerable.Range(0, 97).Select(i => { float angle = i / 96f * Mathf.PI * 2f; return new Vector2(WIDE * 0.5f + Mathf.Sin(angle) * 300f, 700f + Mathf.Sin(angle) * Mathf.Cos(angle) * 300f); }).ToArray();
        page.Stroke(54f, INK * 1.35f, 0f, loop).Stroke(43f, PRINT, 0f, loop);
        for (int i = 0; i + 1 < loop.Length; i += 2) page.Stroke(4f, new Color(0.62f, 0.5f, 0.34f), 0f, loop[i], Vector2.Lerp(loop[i], loop[i + 1], 0.8f));
        foreach ((Action<InkPage, Vector2, float> draw, Vector2 at) in new (Action<InkPage, Vector2, float>, Vector2)[] { (House, V(290, 705)), (Factory, V(610, 700)), (Tree, V(108, 850)), (Tent, V(800, 850)), }) draw(page, at, 0.9f);
        page.Write("WHERE IS THE END?", V(150, 905), 40f, 6f, RED, 1.5f).Write("WEREN'T WE HERE BEFORE?", V(214, 474), 27f, 4.4f, new Color(0.13f, 0.2f, 0.42f), -1.2f);
        page.Stroke(4.5f, RED, 2f, V(622, 898), V(664, 872), V(676, 838)).Stroke(4.5f, RED, 0f, V(660, 852), V(676, 836), V(688, 854));
        for (int i = 0; i < 2; i++) page.Stroke(3.5f, FAINT, 2f, V(90, 322 - i * 118), V(WIDE - 90, 320 - i * 118));
        page.Save(FOLDER + "Endless.png");
    }

    // The real models from above, like toys on the map. On black and on white, because the pipeline keeps no transparency.
    private static int Vehicles()
    {
        const int SHOT = 512, PIXELS = 256;
        string[] names = { "CampPickup", "FuelTanker", "WorkTruck", "MedicineTruck", "ArmoredAmbulance" };
        RenderPipelineAsset own = QualitySettings.renderPipeline;
        QualitySettings.renderPipeline = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
        (Color ambient, AmbientMode mode, bool hadFog) = (RenderSettings.ambientLight, RenderSettings.ambientMode, RenderSettings.fog);
        Scene scene = EditorSceneManager.NewPreviewScene();
        var target = new RenderTexture(SHOT, SHOT, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 };
        var picture = new Texture2D(SHOT, SHOT, TextureFormat.RGB24, false);
        try
        {
            RenderSettings.fog = false;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.86f, 0.8f, 0.76f);
            var sun = new GameObject("Sun").AddComponent<Light>();
            SceneManager.MoveGameObjectToScene(sun.gameObject, scene);
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.93f, 0.82f);
            sun.intensity = 2f;
            sun.transform.rotation = Quaternion.Euler(52f, -40f, 0f);
            var camera = new GameObject("Camera").AddComponent<Camera>();
            SceneManager.MoveGameObjectToScene(camera.gameObject, scene);
            camera.scene = scene;
            camera.enabled = false;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.targetTexture = target;
            camera.orthographic = true;
            camera.orthographicSize = 4.6f;
            camera.transform.rotation = Quaternion.Euler(48f, -38f, 0f);
            camera.transform.position = new Vector3(0f, 1.3f, 0f) - camera.transform.forward * 30f;
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = false;

            Color[] Read(Color behind)
            {
                camera.backgroundColor = behind;
                camera.Render();
                RenderTexture before = RenderTexture.active;
                RenderTexture.active = target;
                picture.ReadPixels(new Rect(0, 0, SHOT, SHOT), 0, 0);
                RenderTexture.active = before;
                return picture.GetPixels();
            }
            foreach (string name in names)
            {
                var vehicle = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Resources/Convoy/{name}.prefab"), scene);
                vehicle.transform.Find("Beams").gameObject.SetActive(false);
                Color[] black = Read(Color.black), white = Read(Color.white);
                UnityEngine.Object.DestroyImmediate(vehicle);
                var small = new Texture2D(PIXELS, PIXELS, TextureFormat.RGBA32, false);
                float Seen(int x, int y) => x < 0 || y < 0 || x >= SHOT || y >= SHOT ? 0f : Mathf.Clamp01(1f - (white[y * SHOT + x].g - black[y * SHOT + x].g));
                for (int y = 0; y < PIXELS; y++)
                {
                    for (int x = 0; x < PIXELS; x++)
                    {
                        Color sum = Color.clear;
                        float shadow = 0f;
                        for (int i = 0; i < 4; i++)
                        {
                            int column = x * 2 + (i & 1), row = y * 2 + (i >> 1);
                            float seen = Seen(column, row);
                            sum += new Color(black[row * SHOT + column].r, black[row * SHOT + column].g, black[row * SHOT + column].b, seen) * 0.25f;
                            for (int j = 0; j < 5; j++) shadow += Seen(column - 8 + j * 3 - 6, row + 14 - j * 3 + 6) * 0.05f;
                        }
                        // It stands on the paper, so it throws a soft shadow down and to the right.
                        float dark = shadow * 0.42f * (1f - sum.a), all = sum.a + dark;
                        Color mixed = all > 0f ? new Color(sum.r, sum.g, sum.b) / all : Color.clear;
                        mixed.a = all;
                        small.SetPixel(x, y, mixed);
                    }
                }
                string path = $"{FOLDER}Vehicle_{name}.png";
                File.WriteAllBytes(path, small.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(small);
                AssetDatabase.ImportAsset(path);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
            target.Release();
            UnityEngine.Object.DestroyImmediate(target);
            UnityEngine.Object.DestroyImmediate(picture);
            QualitySettings.renderPipeline = own;
            (RenderSettings.ambientLight, RenderSettings.ambientMode, RenderSettings.fog) = (ambient, mode, hadFog);
        }
        return names.Length;
    }
    #endregion
}
