using UnityEngine;

/// <summary>A health bar over an enemy's head. No colliders, so nothing can hit it.</summary>
public class EnemyHealthBar : MonoBehaviour
{
    [Tooltip("Its pivot is the bar's left end, so its width is the health that is left.")]
    [SerializeField] private Transform fill;

    /// <summary>0 is empty, 1 is full.</summary>
    public void Show(float amount)
    {
        fill.localScale = new Vector3(Mathf.Clamp01(amount), 1f, 1f);
    }
}