using TMPro;
using UnityEngine;

/// <summary>
/// One pop-up number. It rises, then shrinks away: fading would rebuild the text mesh every frame.
/// CombatFx owns a fixed set of them and reuses the oldest.
/// </summary>
[DefaultExecutionOrder(50)] // After the boss has moved in its own LateUpdate.
public class FloatingText : MonoBehaviour
{
    private const float SHRINK_TIME = 0.25f;
    private const float RISE = 1.8f;
    private const float ADD_WINDOW = 0.2f;

    [SerializeField] private TextMeshPro label;

    private Component source;
    private string format;
    private Transform anchor;
    private Vector3 position;
    private float amount;
    private float size;
    private float lifetime;
    private float startTime = float.NegativeInfinity;

    /// <summary>Makes room for this many letters now, so the first real text does not allocate mid-run.</summary>
    public void Prepare(string longestText)
    {
        label.SetText(longestText);
        label.ForceMeshUpdate();
    }

    /// <summary>With an anchor, the position is measured from it and the text travels along.</summary>
    public void Show(Component newSource, string newFormat, float newAmount, Color color, float newSize, Vector3 newPosition, Transform newAnchor, Quaternion rotation, float seconds)
    {
        source = newSource;
        format = newFormat;
        amount = newAmount;
        size = newSize;
        position = newPosition;
        anchor = newAnchor;
        lifetime = seconds;
        startTime = Time.time;

        label.color = color;
        label.SetText(format, amount);
        transform.rotation = rotation;
        Place(0f);
        gameObject.SetActive(true);
    }

    /// <summary>Adds to this number if it is a fresh one from the same source. Keeps the stronger look of the two.</summary>
    public bool TryAdd(Component newSource, string newFormat, float newAmount, Color color, float newSize)
    {
        if (source != newSource || format != newFormat || Time.time > startTime + ADD_WINDOW) return false;

        amount += newAmount;
        if (newSize > size)
        {
            size = newSize;
            label.color = color;
        }
        label.SetText(format, amount);
        return true;
    }

    // Late, so it stays on an anchor that moved this frame.
    void LateUpdate()
    {
        float age = Time.time - startTime;
        if (age < lifetime)
        {
            Place(age);
            return;
        }
        source = null;
        gameObject.SetActive(false);
    }

    private void Place(float age)
    {
        Vector3 origin = anchor != null ? anchor.position + position : position;
        // Quick at first, then settling.
        float rise = 1f - (1f - age / lifetime) * (1f - age / lifetime);
        transform.position = origin + Vector3.up * (RISE * rise);
        transform.localScale = Vector3.one * (size * Mathf.Clamp01((lifetime - age) / SHRINK_TIME));
    }
}
