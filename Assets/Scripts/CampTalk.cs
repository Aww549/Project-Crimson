using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Short talks at the fire. Now and then somebody says something and somebody else answers, then it is quiet for a while. Only
/// with company, and only while the player looks at the whole camp or at the fire itself.
/// </summary>
public class CampTalk : MonoBehaviour
{
    private const float FIRST = 4f, QUIET = 15f, LONG_QUIET = 25f;
    private const float READ = 1.5f, READ_LETTER = 0.055f, BETWEEN = 0.45f; // Seconds for every line, for every letter, and between two lines.
    private const int CROWD = 5;
    private const float REACH = 0.14f; // How far a bubble rises over a head, as a share of a wide screen.
    private const float SHEET_TOP = 0.7f; // The roster covers everything below, on an upright screen.

    // Kept while the game runs, so nobody repeats what was just said after a run.
    private static readonly List<int> recent = new List<int>();

    private readonly List<(int exchange, int speaker)> fitting = new List<(int, int)>();
    private CampChatter chatter;
    private CampView camp;
    private Camera view;
    private CampBubble bubble;
    private string[] lines;
    private int first, second, talker, line = -1, rank; // No line is said while it is -1.
    private float next;
    private string absent;

    public CampBubble Bubble => bubble;

    public static CampTalk Create(Transform canvas, CampView camp, Camera view, int rank)
    {
        CampBubble bubble = CampBubble.Create(canvas);
        var talk = bubble.gameObject.AddComponent<CampTalk>();
        talk.chatter = Resources.Load<CampChatter>("CampChatter");
        talk.camp = camp;
        talk.view = view;
        talk.bubble = bubble;
        talk.rank = rank;
        talk.next = Time.time + FIRST;
        camp.Crew.Changed += talk.Stop;
        return talk;
    }

    void OnDestroy()
    {
        if (camp != null) camp.Crew.Changed -= Stop;
    }

    // After the camera has moved.
    void LateUpdate()
    {
        bool isAtFire = camp.Inside == SanctuaryBuilding.Campfire;
        if (!camp.IsHome && !isAtFire)
        {
            Stop();
            bubble.HideNow();
            next = Mathf.Max(next, Time.time + FIRST);
            return;
        }
        if (Time.time >= next) Continue();
        if (line >= 0 || bubble.IsVisible) Follow(isAtFire); // Also while it fades.
    }

    private void Follow(bool isAtFire)
    {
        Rect safe = Screen.safeArea;
        Rect free = Rect.MinMaxRect(safe.xMin / Screen.width, safe.yMin / Screen.height, safe.xMax / Screen.width, safe.yMax / Screen.height);
        if (isAtFire && ScreenShape.IsWide) free.xMax = CampView.FREE_SHARE;
        else if (isAtFire) free.yMin = SHEET_TOP;
        Vector2 head = view.WorldToViewportPoint(camp.Crew.Above(talker));
        if (!isAtFire && ScreenShape.IsWide)
        {
            // The camp is small on a wide screen, so a bubble would reach the sign of the Hospital.
            for (int i = 0; i < camp.Buildings.Count; i++)
            {
                CampView.Building place = camp.Buildings[i];
                if (place.building != SanctuaryBuilding.Hospital) continue;
                Rect hospital = CampView.ViewRect(view, place.bounds);
                if (head.y > hospital.yMin - REACH) free.xMax = hospital.xMin;
            }
        }
        // Nobody talks in front of the hero. Whoever sits beside them is covered instead.
        Rect hero = CampView.ViewRect(view, camp.Hero.Bounds);
        if (hero.xMax > free.xMin && hero.xMax < 0.5f && hero.yMax > free.yMin) free.xMin = hero.xMax;
        bubble.Follow(head, free);
    }

    // The next line, the end of a talk, or a new one.
    private void Continue()
    {
        if (line < 0)
        {
            if (!Begin())
            {
                next = Time.time + QUIET;
                return;
            }
            line = 0;
        }
        else if (++line >= lines.Length)
        {
            End();
            bubble.Hide();
            return;
        }
        bool isFirst = line % 2 == 0;
        talker = isFirst ? first : second;
        camp.Crew.Talk(talker, isFirst ? second : first);
        string words = lines[line].Replace("{name}", absent);
        bubble.Say(words);
        next = Time.time + READ + words.Length * READ_LETTER + BETWEEN;
    }

    private void Stop()
    {
        if (line < 0) return;
        End();
        bubble.HideNow();
    }

    private void End()
    {
        line = -1;
        camp.Crew.Talk(-1, -1);
        next = Time.time + CampDice.Range(QUIET, LONG_QUIET);
    }

    // Picks something that fits whoever is here, and was not said for the longest time.
    private bool Begin()
    {
        IReadOnlyList<int> here = camp.Crew.Present;
        GameData data = GameDataManager.Instance.gameData;
        if (chatter == null || here.Count < 2 || RosterRules.IsOverCap(data)) return false; // Over the cap, a marker hangs over the fire.

        fitting.Clear();
        for (int i = 0; i < chatter.exchanges.Length; i++)
        {
            CampChatter.Exchange exchange = chatter.exchanges[i];
            if (rank < exchange.firstRank || rank > exchange.lastRank || exchange.lines.Length == 0 || recent.Contains(i)) continue;
            int start = CampDice.Pick(here.Count);
            for (int j = 0; j < here.Count; j++)
            {
                int place = here[(start + j) % here.Count];
                if (!Fits(exchange.when, camp.Crew.At(place), data, here.Count)) continue;
                fitting.Add((i, place));
                break;
            }
        }
        if (fitting.Count == 0)
        {
            recent.Clear();
            return false;
        }
        (int picked, int speaker) = fitting[CampDice.Pick(fitting.Count)];
        first = speaker;
        do second = here[CampDice.Pick(here.Count)]; while (second == first);
        lines = chatter.exchanges[picked].lines;
        absent = NameOf(chatter.exchanges[picked].when, data);
        recent.Add(picked);
        if (recent.Count > chatter.exchanges.Length / 2) recent.RemoveAt(0);
        return true;
    }

    private static bool Fits(CampChatter.When when, Survivor speaker, GameData data, int present)
    {
        switch (when)
        {
            case CampChatter.When.SomebodyRecovers:
            case CampChatter.When.SeatIsEmpty: return NameOf(when, data) != null;
            case CampChatter.When.Crowded: return present >= CROWD;
            case CampChatter.When.SpeakerIsScarred: return speaker.isScarred;
            case CampChatter.When.SpeakerIsSniper: return Is(speaker, SpecialistClass.Sniper);
            case CampChatter.When.SpeakerIsEngineer: return Is(speaker, SpecialistClass.Engineer);
            case CampChatter.When.SpeakerIsGrenadier: return Is(speaker, SpecialistClass.Grenadier);
            default: return true;
        }
    }

    private static bool Is(Survivor specialist, SpecialistClass kind) => SanctuaryManager.Instance.GetArchetype(specialist.archetypeName)?.specialistClass == kind;

    // Whoever recovers, or whoever is Downed.
    private static string NameOf(CampChatter.When when, GameData data)
    {
        if (when != CampChatter.When.SomebodyRecovers && when != CampChatter.When.SeatIsEmpty) return null;
        SurvivorStatus status = when == CampChatter.When.SomebodyRecovers ? SurvivorStatus.Recovering : SurvivorStatus.Downed;
        return data.specialistRoster.Find(specialist => specialist.status == status)?.survivorName;
    }
}
