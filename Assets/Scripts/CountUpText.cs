using TMPro;
using UnityEngine;

/// <summary>
/// Rolls the numbers in a label to their new values and gives it a small kick. The format takes up to eight numbers,
/// so a whole breakdown can roll as one. Allocates nothing while it rolls. Runs on real time.
/// </summary>
[RequireComponent(typeof(TMP_Text))]
public class CountUpText : MonoBehaviour
{
    private const int MAX_VALUES = 8;
    private const float KICK = 0.16f;
    private const float KICK_SECONDS = 0.22f;
    private const float MAX_STEP = 1f / 30f;

    private readonly float[] from = new float[MAX_VALUES];
    private readonly float[] to = new float[MAX_VALUES];
    private readonly float[] shown = new float[MAX_VALUES];

    private TMP_Text label;
    private string format;
    private float duration;
    private float elapsed;
    private bool isRolling;
    private bool isKicking;

    public static CountUpText On(TMP_Text label)
    {
        var counter = label.gameObject.AddComponent<CountUpText>();
        counter.label = label;
        return counter;
    }

    /// <summary>Shows a value at once.</summary>
    public void Snap(string newFormat, float value)
    {
        shown[0] = to[0] = value;
        isRolling = isKicking = false;
        transform.localScale = Vector3.one;
        format = newFormat;
        Write();
    }

    /// <summary>Rolls from whatever is showing now.</summary>
    public void Roll(string newFormat, float seconds, float value)
    {
        bool isNew = to[0] != value;
        to[0] = value;
        Begin(newFormat, seconds, isNew, true);
    }

    /// <summary>Rolls every number at once, without a kick.</summary>
    public void RollAll(string newFormat, float seconds, float[] values)
    {
        bool isNew = false;
        for (int i = 0; i < values.Length; i++)
        {
            isNew |= to[i] != values[i];
            to[i] = values[i];
        }
        Begin(newFormat, seconds, isNew, false);
    }

    private void Begin(string newFormat, float seconds, bool isNew, bool withKick)
    {
        bool isSameText = format == newFormat;
        format = newFormat;
        if (isNew)
        {
            shown.CopyTo(from, 0);
            duration = seconds;
            elapsed = 0f;
            isRolling = true;
            isKicking = withKick;
        }
        if (!isSameText || isNew) Write();
    }

    void Update()
    {
        if (!isRolling && !isKicking) return;
        elapsed += Mathf.Min(Time.unscaledDeltaTime, MAX_STEP);

        if (isRolling)
        {
            float left = 1f - Mathf.Clamp01(elapsed / duration);
            float progress = 1f - left * left * left;
            bool hasChanged = false;
            for (int i = 0; i < MAX_VALUES; i++)
            {
                float value = Mathf.Round(Mathf.Lerp(from[i], to[i], progress));
                hasChanged |= value != shown[i];
                shown[i] = value;
            }
            if (hasChanged) Write();
            isRolling = left > 0f;
        }

        if (!isKicking) return;
        float kick = 1f - Mathf.Clamp01(elapsed / KICK_SECONDS);
        transform.localScale = Vector3.one * (1f + KICK * kick * kick);
        isKicking = kick > 0f;
    }

    // Hidden mid-roll: end on the right number, at the right size.
    void OnDisable()
    {
        if (label == null || format == null) return;
        to.CopyTo(shown, 0);
        isRolling = isKicking = false;
        transform.localScale = Vector3.one;
        Write();
    }

    private void Write() => label.SetText(format, shown[0], shown[1], shown[2], shown[3], shown[4], shown[5], shown[6], shown[7]);
}