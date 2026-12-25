using UnityEngine;
using UnityEngine.UI;

/// <summary>The way that lies behind the squad, drawn on the map in red pencil from home up to a point on the road.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public class MapLine : MaskableGraphic
{
    private const float WIDE = 11f, WOBBLE = 3.5f;
    private const int PIECES = 14; // Between two stops.

    private float end;

    /// <summary>As in MapRoute.Point.</summary>
    public float End
    {
        set
        {
            if (Mathf.Approximately(end, value)) return;
            end = value;
            SetVerticesDirty();
        }
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        int pieces = Mathf.CeilToInt(end * PIECES);
        if (pieces < 1) return;
        Color32 pencil = color;
        for (int i = 0; i <= pieces; i++)
        {
            float along = Mathf.Min(end, i / (float)PIECES);
            Vector2 at = MapRoute.Point(along), way = (MapRoute.Point(along + 0.01f) - MapRoute.Point(along - 0.01f)).normalized, side = new Vector2(-way.y, way.x);
            // Nobody draws a straight line on their knee.
            at += side * ((Mathf.PerlinNoise(along * 3.1f, 0.5f) - 0.5f) * 2f * WOBBLE);
            float half = WIDE * 0.5f * Mathf.Lerp(0.7f, 1.15f, Mathf.PerlinNoise(along * 5.3f, 7.7f));
            mesh.AddVert(at + side * half, pencil, Vector2.zero);
            mesh.AddVert(at - side * half, pencil, Vector2.zero);
            if (i == 0) continue;
            int next = i * 2;
            mesh.AddTriangle(next - 2, next, next - 1);
            mesh.AddTriangle(next - 1, next, next + 1);
        }
    }
}
