using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The Hospital: the First Aid Kit, and everyone hurt or recovering. The only place in Sanctuary that sells a Medevac.</summary>
public class HospitalPanel : MonoBehaviour
{
    private const float PATIENTS_TOP = 370f;
    private const float PATIENT_HEIGHT = 158f;
    private const float BADGE_HEIGHT = 38f;

    private MenuFactory factory;
    private TextMeshProUGUI noteText;
    private readonly List<GameObject> rows = new List<GameObject>();

    public void Build(MenuFactory menuFactory)
    {
        factory = menuFactory;
        UpgradeRowUI.Create(factory, transform, SanctuaryUpgrade.FirstAidKit, 0f);
        RectTransform heading = MenuFactory.TopStrip(transform, "Trauma Care", 245f, 120f);
        factory.Label(heading, "Heading", new Vector2(0f, 28f), new Vector2(900f, 60f), 50f).text = "TRAUMA CARE";
        noteText = factory.Label(heading, "Note", new Vector2(0f, -28f), new Vector2(900f, 50f), 32f);
    }

    void OnEnable()
    {
        if (factory == null || GameDataManager.Instance == null) return;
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

        // The most urgent come first.
        List<Survivor> roster = GameDataManager.Instance.gameData.specialistRoster;
        foreach (Survivor patient in roster) if (patient.status == SurvivorStatus.Downed && patient.isFinalChance) AddRow(patient);
        foreach (Survivor patient in roster) if (patient.status == SurvivorStatus.Downed && !patient.isFinalChance) AddRow(patient);
        bool anyDowned = rows.Count > 0;
        foreach (Survivor patient in roster) if (patient.status == SurvivorStatus.Recovering) AddRow(patient);

        noteText.text = anyDowned ? "A Medevac works once. After it, they are SCARRED: the next defeat is permanent."
            : rows.Count > 0 ? "Nobody needs a Medevac." : "No patients.";
    }

    private void AddRow(Survivor patient)
    {
        RectTransform row = MenuFactory.TopStrip(transform, patient.survivorName + " Patient", PATIENTS_TOP + rows.Count * PATIENT_HEIGHT, PATIENT_HEIGHT);
        rows.Add(row.gameObject);
        MenuFactory.Card(row, Vector2.zero, new Vector2(900f, PATIENT_HEIGHT - 12f));
        // The ad button takes its space from the text.
        bool hasAd = patient.status == SurvivorStatus.Downed && RewardedAds.IsReady(AdPlacement.EmergencyMedevac);
        float textWidth = hasAd ? 400f : 580f;
        float textX = hasAd ? -230f : -140f;
        factory.LeftLabel(row, "Name", new Vector2(textX, 44f), new Vector2(textWidth, 50f), 42f).text =
            $"{patient.survivorName} <size=75%>T{patient.tier} {patient.archetypeName}</size>";
        SurvivorBadges.Create(row, new Vector2(0.5f, 0.5f), new Vector2(textX - textWidth * 0.5f, -3f), BADGE_HEIGHT, 0f)
            .Show(patient, StatusBadge.Condition(patient));
        factory.LeftLabel(row, "Condition", new Vector2(textX, -48f), new Vector2(textWidth, 38f), 30f).text = Condition(patient);
        if (patient.status != SurvivorStatus.Downed) return;

        GameData data = GameDataManager.Instance.gameData;
        int cost = RosterRules.MedevacCost(patient);
        bool canPay = RosterRules.CanMedevac(data, patient);
        Button button = factory.Button(row, "Medevac " + patient.survivorName, new Vector2(hasAd ? 98f : 310f, 0f), new Vector2(hasAd ? 230f : 240f, 124f), () => Medevac(patient));
        MenuFactory.SetMainButton(button, canPay ? $"MEDEVAC\n{cost} SCRAP" : $"{cost} SCRAP\nNEED {cost - data.totalScrap} MORE", canPay);

        if (!hasAd) return;
        Button adButton = factory.Button(row, "Ad Medevac " + patient.survivorName, new Vector2(329f, 0f), new Vector2(212f, 124f),
            () => RewardedAds.Show(AdPlacement.EmergencyMedevac, () => GameDataManager.Instance.GrantFreeMedevac(patient)));
        MenuFactory.SetButton(adButton, "FREE\nWATCH AD", !RewardedAds.IsBusy);
    }

    private static string Condition(Survivor patient)
    {
        if (patient.status == SurvivorStatus.Recovering) return "Ready in 1 run";
        return patient.isFinalChance ? "<color=#F87171><b>Lost if you start a run</b></color>" : "1 run left to Medevac";
    }

    private static void Medevac(Survivor patient)
    {
        GameDataManager manager = GameDataManager.Instance;
        if (!RosterRules.Medevac(manager.gameData, patient)) return;
        manager.SaveGame();
        AudioManager.Play(SoundId.UpgradeChime);
    }
}
