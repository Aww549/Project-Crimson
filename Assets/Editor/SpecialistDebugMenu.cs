using UnityEditor;
using UnityEngine;

/// <summary>Playtest shortcuts. Editor only, so none of this ships.</summary>
public static class SpecialistDebugMenu
{
    private const string ROOT = "The Last Mile/Debug/";
    private const string SLOTS = ROOT + "Squad Slots/";
    private const string ADD = ROOT + "Add Specialist (Play Mode)/";

    [MenuItem(SLOTS + "Use Save")] private static void SlotsFromSave() => SetSlots(0);
    [MenuItem(SLOTS + "1")] private static void Slots1() => SetSlots(1);
    [MenuItem(SLOTS + "2")] private static void Slots2() => SetSlots(2);
    [MenuItem(SLOTS + "3")] private static void Slots3() => SetSlots(3);

    // Runs whenever the submenu opens, and keeps all four check marks up to date.
    [MenuItem(SLOTS + "Use Save", true)]
    private static bool ShowSlotChecks()
    {
        int current = EditorPrefs.GetInt(RosterRules.SLOT_OVERRIDE_KEY, 0);
        Menu.SetChecked(SLOTS + "Use Save", current == 0);
        for (int i = 1; i <= RosterRules.MAX_SLOTS; i++) Menu.SetChecked(SLOTS + i, current == i);
        return true;
    }

    [MenuItem(ADD + "Sniper T1")] private static void Sniper1() => Add("Sniper", 1);
    [MenuItem(ADD + "Sniper T2")] private static void Sniper2() => Add("Sniper", 2);
    [MenuItem(ADD + "Sniper T3")] private static void Sniper3() => Add("Sniper", 3);
    [MenuItem(ADD + "Engineer T1")] private static void Engineer1() => Add("Engineer", 1);
    [MenuItem(ADD + "Engineer T2")] private static void Engineer2() => Add("Engineer", 2);
    [MenuItem(ADD + "Engineer T3")] private static void Engineer3() => Add("Engineer", 3);
    [MenuItem(ADD + "Grenadier T1")] private static void Grenadier1() => Add("Grenadier", 1);
    [MenuItem(ADD + "Grenadier T2")] private static void Grenadier2() => Add("Grenadier", 2);
    [MenuItem(ADD + "Grenadier T3")] private static void Grenadier3() => Add("Grenadier", 3);

    private static void SetSlots(int slots) => EditorPrefs.SetInt(RosterRules.SLOT_OVERRIDE_KEY, slots);

    [MenuItem(ROOT + "Guarantee Next Rescue (Play Mode)")]
    private static void GuaranteeRescue()
    {
        if (!IsPlaying()) return;
        GameDataManager.Instance.gameData.survivorPityChance = 1f;
        GameDataManager.Instance.SaveGame();
    }

    [MenuItem(ROOT + "Add 500 Scrap (Play Mode)")]
    private static void AddScrap()
    {
        if (IsPlaying()) GameDataManager.Instance.AddScrap(500);
    }

    // These all change the real save, so they need it loaded.
    private static bool IsPlaying()
    {
        if (Application.isPlaying && SanctuaryManager.Instance != null) return true;
        Debug.LogWarning("Enter Play Mode first: this changes the loaded save.");
        return false;
    }

    // Reopen the roster to see it.
    private static void Add(string archetypeId, int tier)
    {
        if (!IsPlaying()) return;

        SurvivorArchetype archetype = SanctuaryManager.Instance.GetArchetype(archetypeId);
        GameDataManager.Instance.AddSpecialist(SanctuaryManager.Instance.CreateSpecialist(archetype, tier));
    }
}
