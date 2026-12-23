using System.Collections.Generic;
using UnityEngine;

/// <summary>Anything the squad can shoot that fights back: every zombie, and every boss body.</summary>
public abstract class EnemyTarget : MonoBehaviour
{
    /// <summary>Every enemy on the road, for Specialist targeting. Killing one removes it from the list.</summary>
    public static readonly List<EnemyTarget> Active = new List<EnemyTarget>();

    public abstract float Health { get; }
    public virtual bool IsLunging => false;
    /// <summary>True for every body of a boss.</summary>
    public virtual bool IsBoss => false;

    /// <summary>isBigHit only changes how the hit looks.</summary>
    public abstract void TakeDamage(float amount, bool isBigHit = false);

    /// <summary>A grenade. Bosses can react to one in their own way.</summary>
    public virtual void TakeBlast(float damage) => TakeDamage(damage, true);

    protected virtual void OnEnable()
    {
        Active.Add(this);
    }

    protected virtual void OnDisable()
    {
        Active.Remove(this);
    }
}