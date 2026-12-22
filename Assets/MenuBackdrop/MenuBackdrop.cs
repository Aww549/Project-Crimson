using System;
using UnityEngine;

/// <summary>
/// Moves the main menu's backdrop: the convoy rolls home while the lights of Sanctuary sweep the sky. Purely visual and
/// self-contained. Nothing else in the game knows about it, so in Phase 5 this whole folder can be swapped for final art.
/// </summary>
public class MenuBackdrop : MonoBehaviour
{
    /// <summary>One part that swings or drifts back and forth around where it was placed.</summary>
    [Serializable]
    private struct Sway
    {
        public Transform part;
        public Vector3 move;
        public Vector3 turn;
        [Tooltip("How much it grows at the top of the swing. 0.1 is 10%.")]
        public float swell;
        public float seconds;
        [Tooltip("0 to 1: where in the swing it starts.")]
        public float phase;

        [NonSerialized] public Vector3 position;
        [NonSerialized] public Quaternion rotation;
        [NonSerialized] public Vector3 scale;
    }

    [Tooltip("Everything beside the road. Built from identical stretches, so jumping back by one of them cannot be seen.")]
    [SerializeField] private Transform roadside;
    [SerializeField] private float stretchLength = 120f;
    [SerializeField] private float speed = 3f;
    [SerializeField] private Sway[] sways;

    void Awake()
    {
        for (int i = 0; i < sways.Length; i++)
        {
            Transform part = sways[i].part;
            sways[i].position = part.localPosition;
            sways[i].rotation = part.localRotation;
            sways[i].scale = part.localScale;
        }
    }

    void Update()
    {
        float time = Time.time;
        roadside.localPosition = new Vector3(0f, 0f, -Mathf.Repeat(time * speed, stretchLength));
        for (int i = 0; i < sways.Length; i++)
        {
            float swing = Mathf.Sin((time / sways[i].seconds + sways[i].phase) * 2f * Mathf.PI);
            sways[i].part.SetLocalPositionAndRotation(sways[i].position + sways[i].move * swing, sways[i].rotation * Quaternion.Euler(sways[i].turn * swing));
            sways[i].part.localScale = sways[i].scale * (1f + sways[i].swell * swing);
        }
    }
}