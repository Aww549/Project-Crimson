using UnityEngine;

/// <summary>
/// A heavy panel beside an open building. It falls into its place once the camera is under way, stops there without a
/// bounce, and leaves twice as fast. Runs on real time. A panel arranges itself again whenever its place changes its size.
/// </summary>
public abstract class DropPanel : MonoBehaviour
{
    private const float WAIT = 0.12f, SECONDS = 0.3f, MAX_STEP = 1f / 30f;

    protected RectTransform rect;
    private float elapsed;
    private bool isLeaving;
    private Vector2 arrangedFor;

    /// <summary>The size of the place it may use.</summary>
    protected Vector2 Room => ((RectTransform)rect.parent).rect.size;

    /// <summary>Where it rests, and how far away it starts from there.</summary>
    protected Vector2 Rest { get; set; }
    protected Vector2 Away { get; set; }

    /// <summary>Works out the place of everything, Rest and Away.</summary>
    protected abstract void Arrange();

    /// <summary>True if something on it changed its size.</summary>
    protected virtual bool IsOutdated => false;

    protected virtual void OnEnable()
    {
        elapsed = 0f;
        isLeaving = false;
        ArrangeNow();
    }

    /// <summary>Goes back where it came from. Returns how long that takes.</summary>
    public float Leave()
    {
        isLeaving = true;
        elapsed = 0f;
        return SECONDS * 0.5f;
    }

    protected virtual void LateUpdate()
    {
        if (Room != arrangedFor || IsOutdated) ArrangeNow();
        if (!isLeaving && elapsed >= WAIT + SECONDS) return;
        elapsed += Mathf.Min(Time.unscaledDeltaTime, MAX_STEP);
        Drop();
    }

    private void ArrangeNow()
    {
        arrangedFor = Room;
        Arrange();
        Drop();
    }

    private void Drop()
    {
        float share = Mathf.Clamp01(isLeaving ? 1f - elapsed / (SECONDS * 0.5f) : (elapsed - WAIT) / SECONDS);
        rect.anchoredPosition = Rest + Away * (1f - share * share);
    }
}
