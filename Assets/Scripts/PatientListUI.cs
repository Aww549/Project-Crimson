using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Everyone hurt or recovering, the most urgent first. The only place in Sanctuary that sells a Medevac.</summary>
public class PatientListUI : PanelBlock
{
    private const float HEAD = 142f, GAP = 14f, PAD = 24f;
    private const float RECOVERING = 158f, DOWNED = 272f, BUTTON = 100f;
    private const float BADGE_HEIGHT = 46f, PORTRAIT = 116f;

    private MenuFactory factory;
    private TextMeshProUGUI noteText;
    private readonly List<GameObject> rows = new List<GameObject>();
    private float height;

    public override float Height => height;

    public static PatientListUI Create(MenuFactory factory, Transform parent)
    {
        var list = MenuFactory.FullScreen(parent, "Patients").gameObject.AddComponent<PatientListUI>();
        list.factory = factory;
        TextMeshProUGUI heading = factory.Line(MenuFactory.FromTop(list.transform, "Heading", 6f, 0f, 60f), 56f, TextAlignmentOptions.Center);
        heading.font = factory.TitleFont;
        heading.text = "TRAUMA CARE";
        list.noteText = factory.Line(MenuFactory.FromTop(list.transform, "Note", 66f, 0f, 70f), 30f, TextAlignmentOptions.Center);
        list.noteText.color = MenuFactory.MUTED_COLOR;
        return list;
    }

    void OnEnable()
    {
        if (GameDataManager.Instance == null) return;
        GameDataManager.Instance.Saved += Refresh;
        RewardedAds.Changed += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        RewardedAds.Changed -= Refresh;
        if (GameDataManager.Instance != null) GameDataManager.Instance.Saved -= Refresh;
    }

    private void Refresh()
    {
        foreach (GameObject row in rows) Destroy(row);
        rows.Clear();
        height = HEAD;

        List<Survivor> roster = GameDataManager.Instance.gameData.specialistRoster;
        foreach (Survivor patient in roster) if (patient.status == SurvivorStatus.Downed && patient.isFinalChance) AddRow(patient);
        foreach (Survivor patient in roster) if (patient.status == SurvivorStatus.Downed && !patient.isFinalChance) AddRow(patient);
        bool anyDowned = rows.Count > 0;
        foreach (Survivor patient in roster) if (patient.status == SurvivorStatus.Recovering) AddRow(patient);

        noteText.text = anyDowned ? "A MEDEVAC LEAVES A SCAR:\nNEXT DEFEAT IS PERMANENT"
            : rows.Count > 0 ? "NOBODY NEEDS A MEDEVAC" : "NO PATIENTS";
    }

    private void AddRow(Survivor patient)
    {
        bool isDowned = patient.status == SurvivorStatus.Downed;
        float high = isDowned ? DOWNED : RECOVERING;
        RectTransform row = MenuFactory.FromTop(transform, patient.survivorName + " Patient", height, 0f, high);
        rows.Add(row.gameObject);
        height += high + GAP;
        MenuFactory.Plate(MenuFactory.FullScreen(row, "Plate"), "UI/Plate", MenuFactory.PLATE_COLOR);

        Portrait.Create(row, new Vector2(0f, 1f), new Vector2(PAD + PORTRAIT * 0.5f - 4f, -20f - PORTRAIT * 0.5f), PORTRAIT).Show(patient);
        const float BESIDE = PAD + PORTRAIT + 12f;
        factory.Line(MenuFactory.FromTop(row, "Name", 14f, PAD, 50f, BESIDE), 42f, TextAlignmentOptions.Left).text = patient.survivorName;
        SurvivorBadges.Create(row, new Vector2(0f, 1f), new Vector2(BESIDE, -88f), BADGE_HEIGHT, 0f).Show(patient, StatusBadge.Condition(patient));
        factory.Line(MenuFactory.FromTop(row, "Condition", 112f, PAD, 36f, BESIDE), 30f, TextAlignmentOptions.Left).text = Condition(patient);
        if (!isDowned) return;

        GameData data = GameDataManager.Instance.gameData;
        bool hasAd = RewardedAds.IsReady(AdPlacement.EmergencyMedevac);
        RectTransform buttons = MenuFactory.FromTop(row, "Buttons", 154f, PAD, BUTTON);
        PriceButton pay = PriceButton.Create(factory, buttons, "Medevac " + patient.survivorName, () => Medevac(patient));
        pay.Show(RosterRules.MedevacCost(patient), data.totalScrap, "MEDEVAC");
        MenuFactory.Fill((RectTransform)pay.transform, 0f, hasAd ? 0.56f : 1f);
        if (!hasAd) return;

        Button watch = factory.Button(buttons, "Ad Medevac " + patient.survivorName, Vector2.zero, Vector2.zero,
            () => RewardedAds.Show(AdPlacement.EmergencyMedevac, () => GameDataManager.Instance.GrantFreeMedevac(patient)));
        MenuFactory.SetButton(watch, "FREE\n<size=75%>WATCH AD</size>", !RewardedAds.IsBusy);
        MenuFactory.Fill((RectTransform)watch.transform, 0.59f, 1f);
    }

    private static string Condition(Survivor patient)
    {
        if (patient.status == SurvivorStatus.Recovering) return "Ready after 1 run";
        return patient.isFinalChance ? "<color=#F87171>Lost if you start a run</color>" : "1 run left to Medevac";
    }

    private static void Medevac(Survivor patient)
    {
        GameDataManager manager = GameDataManager.Instance;
        if (!RosterRules.Medevac(manager.gameData, patient)) return;
        manager.SaveGame();
        AudioManager.Play(SoundId.UpgradeChime);
    }
}
