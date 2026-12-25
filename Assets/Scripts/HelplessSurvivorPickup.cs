using System;
using TMPro;
using UnityEngine;

/// <summary>
/// A stranded Specialist. Locked until the squad has killed every zombie guarding them, then
/// rescued by contact. If a guard reaches the squad instead, the rescue is lost.
/// </summary>
public class HelplessSurvivorPickup : MonoBehaviour
{
    private enum State { Locked, Open, Lost }

    [SerializeField] private HitFlash hitFlash;
    [SerializeField] private MeshFilter figure;
    [SerializeField] private TextMeshPro label;
    [Tooltip("The label ignores fog, so it stays hidden until the squad is this close.")]
    [SerializeField] private float labelDistance = 80f;

    /// <summary>Raised once for each rescue, when its label appears.</summary>
    public static event Action CameIntoView;

    /// <summary>False once a guard got through, when nobody can be rescued here.</summary>
    public bool CanBeRescued => state != State.Lost;

    private Survivor specialist;
    private string title;
    private int guardsLeft;
    private State state;

    // Runs on every spawn, because pickups are pooled.
    void OnEnable()
    {
        label.gameObject.SetActive(false);
    }

    public void Setup(Survivor stranded, int guards)
    {
        specialist = stranded;
        guardsLeft = guards;
#if !SWARM_SIM
        figure.sharedMesh = FigureLibrary.Instance.Stranded(SpecialistRules.IsFemale(stranded));
#endif
        title = $"T{stranded.tier} {stranded.archetypeName.ToUpperInvariant()}\n";
        SetState(guards > 0 ? State.Locked : State.Open);
    }

    public void OnGuardKilled()
    {
        guardsLeft--;
        if (state == State.Locked && guardsLeft == 0) SetState(State.Open);
    }

    public void OnGuardLeaked()
    {
        if (state == State.Locked) SetState(State.Lost);
    }

    void Update()
    {
        if (label.gameObject.activeSelf || PlayerManager.Instance == null) return;

        float distance = transform.position.z - PlayerManager.Instance.transform.position.z;
        if (distance >= labelDistance) return;
        label.gameObject.SetActive(true);
        CameIntoView?.Invoke();
    }

    void OnTriggerEnter(Collider other)
    {
        if (state != State.Open || !other.TryGetComponent(out PlayerManager _)) return;

        RunManager.Instance.SetRescue(specialist);
        AudioManager.Play(SoundId.RescueChime);
        PoolManager.Release(gameObject);
    }

    private void SetState(State newState)
    {
        state = newState;
        switch (state)
        {
            case State.Locked:
                label.text = title + "<color=#FACC15>LOCKED</color>";
                hitFlash.SetRest(FlashState.RescueLocked);
                break;
            case State.Open:
                label.text = title + "<color=#4ADE80>RESCUE</color>";
                hitFlash.SetRest(FlashState.None);
                break;
            case State.Lost:
                label.text = title + "<color=#F87171>LOST</color>";
                hitFlash.SetRest(FlashState.RescueLost);
                break;
        }
    }
}
