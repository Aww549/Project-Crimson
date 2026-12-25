using UnityEngine;

/// <summary>
/// The part of the tutorial that happens on the highway. Watches the run and changes nothing in it: a hand, a light
/// behind a button or a radio line, one at a time, and only while the player still needs it. What was learned is noted in
/// memory and saved with the run's payout, so nothing is written to disk on the road. Not part of swarm builds.
/// </summary>
public class TutorialDirector : MonoBehaviour
{
    private const int PACK_SIZE = 3;
    private const float LINE_PATIENCE = 6f; // A line that had to wait longer than this has missed its moment.

    private GameData data;
    private RadioBanner radio;
    private PlayerMovement movement;
    private ExtractButton extract;
    private float startLaneX;
    private float startTime;

    private Transform hud;
    private GhostHand hand;
    private ButtonGlow skillGlow;
    private ButtonGlow extractGlow;
    private bool wasSkillReady;

    // The one line waiting for the radio.
    private TutorialBeat? waiting;
    private float waitingSince;

    // Asked once per run. Each goes false when its beat is over, so nothing is looked up again on the road.
    private bool needsLanes;
    private bool needsBlast;
    private bool needsExtract;

    /// <summary>Does nothing for a player who has nothing left to learn here.</summary>
    public static void Attach(Transform hud, RadioBanner radio)
    {
        if (GameDataManager.Instance == null) return;
        var director = hud.gameObject.AddComponent<TutorialDirector>();
        director.hud = hud;
        director.radio = radio;
    }

    void Start()
    {
        data = GameDataManager.Instance.gameData;
        movement = PlayerManager.Instance.GetComponent<PlayerMovement>();
        startLaneX = movement.LaneX;
        startTime = Time.time;

        needsLanes = TutorialRules.MayShow(data, TutorialBeat.SwitchLanes);
        needsBlast = SpecialistSquad.Instance.HasGrenadier && TutorialRules.MayShow(data, TutorialBeat.Blast);
        needsExtract = RunManager.Instance.IsEndless && TutorialRules.MayShow(data, TutorialBeat.FirstExtract);

        // Built now and hidden, so nothing is created on the road.
        if (needsLanes)
        {
            hand = GhostHand.Create(hud);
            hand.gameObject.SetActive(false);
        }
        if (needsBlast)
        {
            var button = FindAnyObjectByType<SkillButton>(FindObjectsInactive.Include);
            skillGlow = ButtonGlow.BehindRound((RectTransform)button.transform).InDaylight();
#if !SWARM_SIM
            button.TutorialLight = skillGlow;
#endif
        }
        if (needsExtract)
        {
            extract = FindAnyObjectByType<ExtractButton>(FindObjectsInactive.Include);
            extractGlow = ButtonGlow.Behind((RectTransform)extract.transform).InDaylight();
        }
        if (TutorialRules.MayShow(data, TutorialBeat.OtherLane)) ZombieLogic.CrossedOver += OnCrossedOver;
        if (TutorialRules.MayShow(data, TutorialBeat.FirstRescue)) HelplessSurvivorPickup.CameIntoView += OnRescueInView;
    }

    void OnDestroy()
    {
        ZombieLogic.CrossedOver -= OnCrossedOver;
        HelplessSurvivorPickup.CameIntoView -= OnRescueInView;
    }

    void Update()
    {
        if (RunManager.Instance.State != RunState.Running)
        {
            HideAll();
            return;
        }
        if (needsLanes) TeachLanes();
        if (needsBlast) TeachBlast();
        if (needsExtract) TeachExtract();
        if (waiting.HasValue) TryToSay();
    }

    private void HideAll()
    {
        if (hand != null) hand.gameObject.SetActive(false);
        if (skillGlow != null) skillGlow.IsOn = false;
        if (extractGlow != null) extractGlow.IsOn = false;
        waiting = null;
    }

    // Buttons
    #region
    private void TeachLanes()
    {
        if (movement.LaneX != startLaneX)
        {
            needsLanes = false;
            hand.gameObject.SetActive(false);
            TutorialRules.MarkDone(data, TutorialBeat.SwitchLanes);
            return;
        }
        if (!hand.gameObject.activeSelf && Time.time - startTime >= Delay(TutorialBeat.SwitchLanes)) hand.gameObject.SetActive(true);
    }

    private void TeachBlast()
    {
        // Counts however it was fired, button or key, and whether or not it was pointed at.
        bool isReady = SpecialistSquad.Instance.IsSkillReady;
        if (wasSkillReady && !isReady)
        {
            needsBlast = false;
            skillGlow.IsOn = false;
            TutorialRules.MarkDone(data, TutorialBeat.Blast);
            return;
        }
        wasSkillReady = isReady;

        // Starts with a pack worth a grenade, and stays until the lane is empty.
        int targets = isReady && !needsLanes ? CountTargets() : 0;
        if (targets >= PACK_SIZE) skillGlow.IsOn = true;
        else if (targets == 0) skillGlow.IsOn = false;
    }

    private int CountTargets()
    {
        int count = 0;
        float squadZ = movement.transform.position.z;
        for (int i = 0; i < EnemyTarget.Active.Count; i++)
        {
            Vector3 position = EnemyTarget.Active[i].transform.position;
            float ahead = position.z - squadZ;
            bool isInLane = Mathf.Abs(position.x - movement.LaneX) < movement.laneDistance * 0.5f;
            if (isInLane && ahead > 0f && ahead < SpecialistSquad.Instance.SkillRange) count++;
        }
        return count;
    }

    private void TeachExtract()
    {
        bool isOpen = extract.gameObject.activeSelf;
        if (isOpen && !extractGlow.IsOn)
        {
            extractGlow.IsOn = true;
            Say(TutorialBeat.FirstExtract);
            // Now, because taking the offer ends the run at once.
            TutorialRules.MarkShown(data, TutorialBeat.FirstExtract);
        }
        else if (!isOpen && extractGlow.IsOn)
        {
            extractGlow.IsOn = false;
            needsExtract = false;
        }
    }
    #endregion

    // Radio
    #region
    private void OnCrossedOver()
    {
        ZombieLogic.CrossedOver -= OnCrossedOver;
        if (!waiting.HasValue) Say(TutorialBeat.OtherLane);
    }

    private void OnRescueInView()
    {
        HelplessSurvivorPickup.CameIntoView -= OnRescueInView;
        Say(TutorialBeat.FirstRescue); // Replaces any other line still waiting: this one cannot wait.
    }

    private void Say(TutorialBeat beat)
    {
        waiting = beat;
        waitingSince = Time.time;
    }

    // Never talks over the stage's own story, or during a boss fight.
    private void TryToSay()
    {
        TutorialBeat beat = waiting.Value;
        float waited = Time.time - waitingSince - Delay(beat);
        if (waited < 0f) return;
        if (waited > LINE_PATIENCE || RunManager.Instance.IsBossFight)
        {
            waiting = null;
            return;
        }
        if (!radio.TryShow(Line(beat))) return;
        waiting = null;
        if (beat != TutorialBeat.FirstExtract) TutorialRules.MarkShown(data, beat);
    }

    private static string Line(TutorialBeat beat)
    {
        string bonus = SquadText.Percent(RunConfig.OrDefault(GameDataManager.Instance.RunConfig).ExtractionBonus);
        return TutorialConfig.Loaded.Step(beat).line.Replace("{bonus}", bonus);
    }
    #endregion

    private static float Delay(TutorialBeat beat) => TutorialConfig.Loaded.Step(beat).delay;
}
