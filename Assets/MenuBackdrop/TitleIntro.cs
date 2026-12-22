using System;
using UnityEngine;

/// <summary>Brings the title's parts in one after another, once each time the main menu loads. Then it does nothing.</summary>
public class TitleIntro : MonoBehaviour
{
    [Serializable]
    private struct Part
    {
        public CanvasGroup group;
        public Vector2 from;
        public float delay;

        [NonSerialized] public Vector2 rest;
    }

    private const float SECONDS = 0.55f;
    private const float MAX_STEP = 1f / 30f;

    [SerializeField] private Part[] parts;

    private float elapsed;

    void Awake()
    {
        for (int i = 0; i < parts.Length; i++) parts[i].rest = ((RectTransform)parts[i].group.transform).anchoredPosition;
        Place();
    }

    void Update()
    {
        elapsed += Mathf.Min(Time.unscaledDeltaTime, MAX_STEP);
        if (Place()) enabled = false;
    }

    private bool Place()
    {
        bool isDone = true;
        foreach (Part part in parts)
        {
            float progress = Mathf.Clamp01((elapsed - part.delay) / SECONDS);
            float left = (1f - progress) * (1f - progress) * (1f - progress);
            part.group.alpha = Mathf.Clamp01(progress * 1.8f);
            ((RectTransform)part.group.transform).anchoredPosition = part.rest + part.from * left;
            isDone &= progress >= 1f;
        }
        return isDone;
    }
}