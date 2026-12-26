using UnityEngine;

/// <summary>
/// The blood and sparks that fly off whatever a bullet hits, and the shots of the riflemen in the background. CombatFx owns the only one. Six particle systems with a
/// fixed size, each drawn in one call, so any number of hits costs the same and allocates nothing.
/// </summary>
public class HitSpray : MonoBehaviour
{
    private const int MAX_DROPS = 560;
    private const int MAX_SPARKS = 80;
    private const int MAX_STAINS = 48;
    private const int MAX_TRACERS = 6;
    private const float GRAVITY = 1.5f; // Times the normal one.
    private const float STAIN_HEIGHT = 0.03f; // On the road, under the lane warnings.

    private const int HIT_DROPS = 13;
    private const int BIG_HIT_DROPS = 22;
    private const int KILL_DROPS = 40;
    private const int EXIT_DROPS = 5; // Out of the back.
    private const int KILL_STAINS = 3;
    private const int SPARKS = 6;
    private const float TRACER_SPEED = 75f;
    private const float TRACER_SIZE = 0.05f;
    private const float SHARD_GRAVITY = 1.5f;
    private const int MAX_DUST = 110;

    // Dark and matte, and never as bright as a warning.
    private static readonly Color FRESH = new Color(0.5f, 0.012f, 0.016f);
    private static readonly Color DARK = new Color(0.2f, 0.004f, 0.01f);
    private static readonly Color STAIN = new Color(0.12f, 0.004f, 0.008f, 0.8f);

    // Dim, because the leader's and the Specialists' shots are the ones that count.
    private static readonly Color TRACER = new Color(1f, 0.85f, 0.6f, 0.3f);

    private ParticleSystem drops;
    private ParticleSystem stains;
    private ParticleSystem sparks;
    private ParticleSystem tracers;
    private ParticleSystem shards;
    private ParticleSystem dust;
    // Never UnityEngine.Random: spawns share that.
    private readonly System.Random random = new System.Random();

    public static HitSpray Create(Transform parent)
    {
        var spray = new GameObject("HitSpray").AddComponent<HitSpray>();
        spray.transform.SetParent(parent, false);
        FlashPalette palette = FlashPalette.Instance;
        spray.drops = spray.AddSystem("Blood", palette.bloodMaterial, MAX_DROPS, GRAVITY, ParticleSystemRenderMode.Stretch);
        spray.sparks = spray.AddSystem("Sparks", palette.sparkMaterial, MAX_SPARKS, GRAVITY, ParticleSystemRenderMode.Stretch);
        spray.stains = spray.AddSystem("Stains", palette.bloodMaterial, MAX_STAINS, 0f, ParticleSystemRenderMode.HorizontalBillboard);
        spray.tracers = spray.AddSystem("Tracers", palette.sparkMaterial, MAX_TRACERS, 0f, ParticleSystemRenderMode.Stretch);
        spray.shards = spray.AddSystem("ShieldShards", palette.shieldPieceMaterial, SLIVERS, SHARD_GRAVITY, ParticleSystemRenderMode.Mesh);
        spray.dust = spray.AddSystem("Dust", palette.bloodMaterial, MAX_DUST, 0f, ParticleSystemRenderMode.Mesh);
        var cloud = spray.dust.GetComponent<ParticleSystemRenderer>();
        cloud.mesh = Puff();
        cloud.enableGPUInstancing = false;
        ParticleSystem.SizeOverLifetimeModule growing = spray.dust.sizeOverLifetime;
        growing.enabled = true;
        growing.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.35f, 1f, 1f));
        var view = spray.shards.GetComponent<ParticleSystemRenderer>();
        view.mesh = palette.shieldCell;
        view.alignment = ParticleSystemRenderSpace.World;
        view.enableGPUInstancing = false; // The effect shader has no instanced version.
        return spray;
    }

    private ParticleSystem AddSystem(string title, Material material, int max, float gravity, ParticleSystemRenderMode mode)
    {
        var child = new GameObject(title);
        child.transform.SetParent(transform, false);
        var system = child.AddComponent<ParticleSystem>();
        system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        ParticleSystem.MainModule main = system.main;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = max;
        main.gravityModifier = gravity;
        ParticleSystem.EmissionModule emission = system.emission;
        emission.enabled = false; // Only what Emit asks for.
        ParticleSystem.ShapeModule shape = system.shape;
        shape.enabled = false;

        // Drops shrink away. Stains keep their size and soak in.
        if (mode == ParticleSystemRenderMode.Stretch)
        {
            ParticleSystem.SizeOverLifetimeModule size = system.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.6f, 0.85f), new Keyframe(1f, 0f)));
        }
        else
        {
            var fade = new Gradient();
            fade.SetKeys(new[] { new GradientColorKey(Color.white, 0f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.5f), new GradientAlphaKey(0f, 1f) });
            ParticleSystem.ColorOverLifetimeModule color = system.colorOverLifetime;
            color.enabled = true;
            color.color = fade;
        }

        var view = child.GetComponent<ParticleSystemRenderer>();
        view.sharedMaterial = material;
        view.renderMode = mode;
        view.velocityScale = 0.035f;
        view.lengthScale = 1.1f;
        view.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        view.receiveShadows = false;
        system.Play();
        return system;
    }

    /// <summary>Blood from a wound, mostly back toward the shooter and to both sides. Size is 1 for a zombie.</summary>
    public void Blood(Vector3 at, float size, bool isBigHit)
    {
        Burst(at, size, isBigHit ? BIG_HIT_DROPS : HIT_DROPS, isBigHit ? 1.25f : 1f);
        Exit(at, size);
    }

    /// <summary>A bigger burst, and a stain that stays on the road for a moment.</summary>
    public void Kill(Vector3 at, float size)
    {
        Burst(at, size, KILL_DROPS, 1.4f);
        for (int i = 0; i < KILL_STAINS; i++)
        {
            var stain = new ParticleSystem.EmitParams
            {
                position = new Vector3(at.x + Range(-0.5f, 0.5f) * size, STAIN_HEIGHT + i * 0.005f, at.z + Range(-0.4f, 0.7f) * size),
                velocity = Vector3.zero,
                startSize = (i == 0 ? Range(1.6f, 2.1f) : Range(0.5f, 1f)) * size,
                startLifetime = Range(2.2f, 3f),
                startColor = STAIN
            };
            stains.Emit(stain, 1);
        }
    }

    /// <summary>A bullet stopped by steel.</summary>
    public void Sparks(Vector3 at)
    {
        for (int i = 0; i < SPARKS; i++)
        {
            var spark = new ParticleSystem.EmitParams
            {
                position = at,
                velocity = new Vector3(Range(-6f, 6f), Range(1f, 7f), Range(-7f, 1f)),
                startSize = Range(0.08f, 0.14f),
                startLifetime = Range(0.15f, 0.35f),
                startColor = Color.white
            };
            sparks.Emit(spark, 1);
        }
    }

    /// <summary>One faint shot straight up the road. It only looks like one, and is gone after this many meters.</summary>
    public void Tracer(Vector3 from, float distance)
    {
        var tracer = new ParticleSystem.EmitParams
        {
            position = from,
            velocity = Vector3.forward * TRACER_SPEED,
            startSize = TRACER_SIZE,
            startLifetime = distance / TRACER_SPEED,
            startColor = TRACER
        };
        tracers.Emit(tracer, 1);
    }

    private const int SLIVERS = 18;

    /// <summary>The squad's shield breaks like thin glass. The slivers keep up with the squad, so they never fly through it.</summary>
    public void Shatter(Vector3 squad, float squadSpeed)
    {
        for (int i = 0; i < SLIVERS; i++)
        {
            // Spread evenly over the pane, then shaken out of line.
            float across = (i % 6 + 0.5f) / 3f - 1f, up = (i / 6 + 0.5f) / 3f;
            Vector3 at = ShieldWall.Bend(new Vector3((across + Range(-0.13f, 0.13f)) * ShieldWall.HALF_WIDTH, (up + Range(-0.13f, 0.13f)) * ShieldWall.HEIGHT, 0f));
            var shard = new ParticleSystem.EmitParams
            {
                position = new Vector3(squad.x + at.x, at.y, squad.z + ShieldWall.DISTANCE + at.z),
                velocity = new Vector3(at.x * 2.2f + Range(-1.2f, 1.2f), Range(1.2f, 4.6f), squadSpeed + Range(1.5f, 6f)),
                startSize = Range(0.45f, 1.15f),
                startLifetime = Range(0.4f, 0.75f),
                startColor = Color.Lerp(new Color(0.24f, 0.56f, 1f, 0.6f), new Color(0.72f, 0.88f, 1f, 0.75f), Range(0f, 1f)),
                rotation3D = new Vector3(Range(0f, 360f), Range(0f, 360f), Range(0f, 360f)),
                angularVelocity3D = new Vector3(Range(-520f, 520f), Range(-380f, 380f), Range(-380f, 380f))
            };
            shards.Emit(shard, 1);
        }
    }

    // A small lump with flat faces, lighter on top. The same for every puff, only turned and scaled.
    private static Mesh Puff()
    {
        float g = (1f + Mathf.Sqrt(5f)) * 0.5f;
        Vector3[] points = { new Vector3(-1, g, 0), new Vector3(1, g, 0), new Vector3(-1, -g, 0), new Vector3(1, -g, 0), new Vector3(0, -1, g), new Vector3(0, 1, g), new Vector3(0, -1, -g), new Vector3(0, 1, -g), new Vector3(g, 0, -1), new Vector3(g, 0, 1), new Vector3(-g, 0, -1), new Vector3(-g, 0, 1) };
        int[] faces = { 0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8, 3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1 };
        var corners = new Vector3[faces.Length];
        var colors = new Color32[faces.Length]; // Particles read nothing else from a mesh.
        var middle = new Vector2[faces.Length]; // The shader cuts its drops round from here.
        var order = new int[faces.Length];
        for (int i = 0; i < faces.Length; i++)
        {
            corners[i] = points[faces[i]].normalized * 0.5f;
            order[i] = i;
            middle[i] = Vector2.one * 0.5f;
        }
        for (int i = 0; i < faces.Length; i += 3)
        {
            Vector3 side = (corners[i] + corners[i + 1] + corners[i + 2]).normalized;
            float light = Mathf.Lerp(0.62f, 1f, side.y * 0.5f + 0.5f);
            for (int corner = 0; corner < 3; corner++) colors[i + corner] = new Color(light, light, light, 1f);
        }
        var puff = new Mesh { name = "Puff", vertices = corners, colors32 = colors, uv = middle, triangles = order };
        puff.UploadMeshData(true);
        return puff;
    }

    /// <summary>A few puffs behind the wheels of a vehicle. They take the color of the haze, so they belong to every sector.</summary>
    public void Dust(Vector3 at, float speed)
    {
        Color color = Color.Lerp(RenderSettings.fogColor, new Color(0.55f, 0.48f, 0.4f), 0.45f);
        for (int side = -1; side <= 1; side += 2)
        {
            color.a = Range(0.12f, 0.24f);
            var puff = new ParticleSystem.EmitParams
            {
                position = at + new Vector3(side * 0.85f + Range(-0.2f, 0.2f), Range(0f, 0.15f), Range(-0.4f, 0.2f)),
                velocity = new Vector3(side * Range(0.2f, 1.3f), Range(0.5f, 1.5f), speed * Range(0.02f, 0.12f)),
                startSize = Range(0.7f, 1.5f),
                startLifetime = Range(0.5f, 1.1f),
                rotation3D = new Vector3(Range(-25f, 25f), Range(0f, 360f), 0f),
                startColor = color
            };
            dust.Emit(puff, 1);
        }
    }

    private void Burst(Vector3 at, float size, int count, float force)
    {
        for (int i = 0; i < count; i++)
        {
            var drop = new ParticleSystem.EmitParams
            {
                position = at + new Vector3(Range(-0.15f, 0.15f), Range(-0.2f, 0.2f), 0f) * size,
                velocity = new Vector3(Range(-3.2f, 3.2f), Range(0.5f, 5f), Range(-4f, 2f)) * force,
                startSize = Range(0.13f, 0.36f) * Mathf.Lerp(1f, size, 0.5f),
                startLifetime = Range(0.3f, 0.6f),
                startColor = Color.Lerp(DARK, FRESH, Range(0f, 1f))
            };
            drops.Emit(drop, 1);
        }
    }

    // Through the body: a narrow spray up the road behind it.
    private void Exit(Vector3 at, float size)
    {
        for (int i = 0; i < EXIT_DROPS; i++)
        {
            var drop = new ParticleSystem.EmitParams
            {
                position = at + new Vector3(Range(-0.1f, 0.1f), Range(0.1f, 0.4f), 0.9f) * size,
                velocity = new Vector3(Range(-1.6f, 1.6f), Range(2f, 5.5f), Range(5f, 10f)),
                startSize = Range(0.14f, 0.3f) * Mathf.Lerp(1f, size, 0.5f),
                startLifetime = Range(0.3f, 0.5f),
                startColor = Color.Lerp(DARK, FRESH, Range(0.3f, 1f))
            };
            drops.Emit(drop, 1);
        }
    }

    private float Range(float from, float to) => Mathf.Lerp(from, to, (float)random.NextDouble());
}
