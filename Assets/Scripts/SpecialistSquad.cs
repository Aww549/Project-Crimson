using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The Specialists fighting in this run. Snipers and Engineers fire on their own;
/// the Grenadier waits for the skill button.
/// </summary>
public class SpecialistSquad : MonoBehaviour
{
    private class Unit
    {
        public SurvivorArchetype archetype;
        public Transform visual; // Where the shots are aimed from.
        public Transform figure; // Who is seen, a little to the side.
        public float damageMultiplier;
        public float cooldown;
        public float cooldownLeft;
    }

    private const float SHOT_HEIGHT = 1.2f;
    private const float PIERCE_RADIUS = 1.2f;
    // Where the flash shows, at the end of every Specialist's barrel.
    private static readonly Vector3 MUZZLE_OFFSET = new Vector3(0.09f, 1.39f, 1f);
    // Lunging zombies can be level with the squad for a moment before contact.
    private const float BEHIND_TOLERANCE = 1f;
    private const float EMPTY_ROAD_THROW = 18f;

    // Where they aim from: one row behind the leader, centered in the lane. SquadFormation has where they are seen.
    private const float ROW_OFFSET = 1.4f;
    private const float ROW_DEPTH = 1.5f;
    private const float ROW_SPACING = 1.35f;

    [SerializeField] private PlayerManager player;
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private SkillButton skillButton;
    [SerializeField] private GameObject grenadePrefab;
    [SerializeField] private GameObject tracerPrefab;

    public static SpecialistSquad Instance { get; private set; }

    private readonly List<Unit> units = new List<Unit>(RosterRules.MAX_SLOTS);
    private Unit grenadier;
    private bool wasSkillReady = true;

    /// <summary>Applies to Scrap from kills and Vaults.</summary>
    public float ScrapMultiplier { get; private set; } = 1f;

    /// <summary>Extra Shamblers and Runners, as a fraction. 0 is none.</summary>
    public float ExtraZombies { get; private set; }

    public bool HasGrenadier => grenadier != null;

    public bool IsSkillReady => grenadier != null && grenadier.cooldownLeft <= 0f;

    /// <summary>How far ahead a grenade finds a target.</summary>
    public float SkillRange => grenadier != null ? grenadier.archetype.range : 0f;

    /// <summary>How far back the riflemen must start to leave room for the Specialists.</summary>
    public float FormationDepth => units.Count > 0 ? ROW_DEPTH : 0f;

    // Everything is totalled here, so other scripts can read it from Start.
    void Awake()
    {
        Instance = this;
        if (GameDataManager.Instance == null || SanctuaryManager.Instance == null) return;

        GameData data = GameDataManager.Instance.gameData;
        SquadModifiers squad = SquadModifiers.Of(data, SanctuaryManager.Instance.GetTrait);
        ScrapMultiplier = 1f + squad.scrapBonus;
        ExtraZombies = squad.extraZombies;

        foreach (Survivor specialist in RosterRules.GetDeployed(data))
        {
            SurvivorArchetype archetype = SanctuaryManager.Instance.GetArchetype(specialist.archetypeName);
            if (archetype == null) continue;

            Unit unit = AddUnit(specialist, archetype);
            foreach (string traitId in specialist.traitIds)
            {
                Trait trait = SanctuaryManager.Instance.GetTrait(traitId);
                if (trait != null) unit.cooldown *= 1f + trait.ownCooldownPenalty;
            }
        }
        foreach (Unit unit in units) unit.cooldown *= 1f - squad.cooldownReduction;
        ArrangeRow();
    }

    private void ArrangeRow()
    {
        for (int i = 0; i < units.Count; i++)
        {
            float x = (i - (units.Count - 1) * 0.5f) * ROW_SPACING;
            // The negative height puts their feet on the road.
            units[i].visual.localPosition = new Vector3(x, -transform.position.y, -ROW_OFFSET);
#if !SWARM_SIM
            SquadFormation.Spot spot = SquadFormation.Specialist(i, units.Count);
            units[i].figure.localPosition = spot.position - new Vector3(x, 0f, -ROW_OFFSET);
            player.playerVisuals.AddLeaning(units[i].figure, spot.yaw);
#endif
        }
    }

    void Start()
    {
        skillButton.gameObject.SetActive(grenadier != null);
        skillButton.Pressed += UseSkill;
    }

    void OnDestroy()
    {
        if (skillButton != null) skillButton.Pressed -= UseSkill;
        if (Instance == this) Instance = null;
    }

    /// <summary>Makes every Specialist ready to fire again at once.</summary>
    public void ResetCooldowns()
    {
        foreach (Unit unit in units) unit.cooldownLeft = 0f;
        if (grenadier != null) skillButton.ShowReset();
    }

    private Unit AddUnit(Survivor specialist, SurvivorArchetype archetype)
    {
        Transform visual = Instantiate(archetype.visualPrefab, transform).transform;
        MeshFilter figure = visual.GetComponentInChildren<MeshFilter>();
#if !SWARM_SIM
        int tier = TestLooks.Tier(specialist.tier);
        figure.sharedMesh = FigureLibrary.Instance.Specialist(archetype.specialistClass, tier, SpecialistRules.IsFemale(specialist));
        SpecialistLooks.Instance.Dress(figure.GetComponent<MeshRenderer>(), specialist, archetype.specialistClass, tier);
#endif
        var unit = new Unit
        {
            archetype = archetype,
            visual = visual,
            figure = figure.transform,
            damageMultiplier = archetype.DamageForTier(specialist.tier),
            cooldown = archetype.cooldown
        };
        units.Add(unit);
        if (archetype.specialistClass == SpecialistClass.Grenadier) grenadier = unit;
        return unit;
    }

    void Update()
    {
        if (RunManager.Instance.State != RunState.Running) return;

        foreach (Unit unit in units)
        {
            unit.cooldownLeft = Mathf.Max(0f, unit.cooldownLeft - Time.deltaTime);
            if (unit.cooldownLeft > 0f) continue;

            // With no target the shot is held, not wasted.
            bool fired = false;
            if (unit.archetype.specialistClass == SpecialistClass.Sniper) fired = FireSniper(unit);
            else if (unit.archetype.specialistClass == SpecialistClass.Engineer) fired = FireEngineer(unit);
            if (fired) unit.cooldownLeft = unit.cooldown;
        }

        if (grenadier == null) return;
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) UseSkill();
        skillButton.ShowCooldown(grenadier.cooldownLeft, grenadier.cooldown);

        bool isSkillReady = grenadier.cooldownLeft <= 0f;
        if (isSkillReady && !wasSkillReady) AudioManager.Play(SoundId.SkillReady);
        wasSkillReady = isSkillReady;
    }

    /// <summary>Throws the grenade if it is ready.</summary>
    public void UseSkill()
    {
        if (grenadier == null || RunManager.Instance.State != RunState.Running) return;
        if (grenadier.cooldownLeft > 0f)
        {
            skillButton.ShowTooEarly();
            return;
        }

        grenadier.cooldownLeft = grenadier.cooldown;
        float squadZ = transform.position.z;
        if (!Grenade.TryFindTarget(movement.LaneX, squadZ, grenadier.archetype.range, movement.laneDistance, out float targetZ))
        {
            targetZ = squadZ + EMPTY_ROAD_THROW;
        }

        Vector3 from = Muzzle(grenadier);
        GameObject grenade = PoolManager.Instance.Spawn(grenadePrefab, from, Quaternion.identity);
        grenade.GetComponent<Grenade>().Throw(
            from, new Vector3(movement.LaneX, 0f, targetZ), movement.laneDistance, Damage(grenadier));
        CombatFx.MuzzleFlash(grenadier.figure, MUZZLE_OFFSET);
    }

    // The highest-health enemy in this lane, or lunging from either one. Pierces everything on the way.
    private bool FireSniper(Unit sniper)
    {
        EnemyTarget target = null;
        foreach (EnemyTarget enemy in EnemyTarget.Active)
        {
            if (!IsInRange(enemy, sniper.archetype.range)) continue;
            if (!enemy.IsLunging && !IsInLane(enemy, movement.LaneX)) continue;
            if (target == null || enemy.Health > target.Health) target = enemy;
        }
        if (target == null) return false;

        Vector3 from = ShotOrigin(sniper);
        Vector3 to = target.transform.position;
        float damage = Damage(sniper);

        // Backwards, because killed zombies leave the list.
        for (int i = EnemyTarget.Active.Count - 1; i >= 0; i--)
        {
            if (i >= EnemyTarget.Active.Count) continue; // A pair of bosses leaves two places at once.
            EnemyTarget enemy = EnemyTarget.Active[i];
            if (enemy == target || IsOnShotPath(enemy.transform.position, from, to)) enemy.TakeDamage(damage, true);
        }
        ShowShot(sniper, to);
        return true;
    }

    // The nearest zombie in the other lane. With none there, the boss in this one: hurting a boss always takes
    // the squad to its lane.
    private bool FireEngineer(Unit engineer)
    {
        EnemyTarget target = null;
        EnemyTarget boss = null;
        foreach (EnemyTarget enemy in EnemyTarget.Active)
        {
            if (!IsInRange(enemy, engineer.archetype.range)) continue;
            if (enemy.IsBoss)
            {
                if (IsInLane(enemy, movement.LaneX)) boss = enemy;
                continue;
            }
            if (!IsInLane(enemy, -movement.LaneX)) continue;
            if (target == null || enemy.transform.position.z < target.transform.position.z) target = enemy;
        }
        if (target == null) target = boss;
        if (target == null) return false;

        ShowShot(engineer, target.transform.position);
        target.TakeDamage(Damage(engineer));
        return true;
    }

    private float Damage(Unit unit) => player.bulletDamage * unit.damageMultiplier;

    private static Vector3 ShotOrigin(Unit unit) => unit.visual.position + Vector3.up * SHOT_HEIGHT;

    // Only for the eye: damage always counts from ShotOrigin.
    private static Vector3 Muzzle(Unit unit) => unit.figure.TransformPoint(MUZZLE_OFFSET);

    private bool IsInRange(EnemyTarget enemy, float range)
    {
        float ahead = enemy.transform.position.z - transform.position.z;
        return ahead > -BEHIND_TOLERANCE && ahead < range;
    }

    private bool IsInLane(EnemyTarget enemy, float laneX)
    {
        return Mathf.Abs(enemy.transform.position.x - laneX) < movement.laneDistance * 0.5f;
    }

    private static bool IsOnShotPath(Vector3 point, Vector3 from, Vector3 to)
    {
        var start = new Vector2(from.x, from.z);
        Vector2 path = new Vector2(to.x, to.z) - start;
        Vector2 offset = new Vector2(point.x, point.z) - start;
        float along = Vector2.Dot(offset, path) / Mathf.Max(path.sqrMagnitude, 0.01f);
        return along >= 0f && along <= 1f && (offset - path * along).sqrMagnitude < PIERCE_RADIUS * PIERCE_RADIUS;
    }

    private void ShowShot(Unit unit, Vector3 to)
    {
        AudioManager.Play(unit.archetype.shotSound);
        CombatFx.MuzzleFlash(unit.figure, MUZZLE_OFFSET);

        Vector3 from = Muzzle(unit);
        Vector3 path = to - from;
        if (path.sqrMagnitude < 0.01f) return;

        GameObject tracer = PoolManager.Instance.Spawn(tracerPrefab, from + path * 0.5f, Quaternion.LookRotation(path));
        float width = unit.archetype.tracerWidth;
        tracer.GetComponent<PooledEffect>().Play(new Vector3(width, width, path.magnitude), unit.archetype.tracerMaterial);
    }
}
