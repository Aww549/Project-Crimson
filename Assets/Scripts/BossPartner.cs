using UnityEngine;

/// <summary>
/// The second body of a boss that comes as a pair. A child of the BossController, which moves it, decides which
/// of the two is shielded, and owns their one health bar.
/// </summary>
public class BossPartner : EnemyTarget
{
    [SerializeField] private BossController boss;
    [SerializeField] private HitFlash hitFlash;
    [SerializeField] private HitPunch hitPunch;
    [SerializeField] private GameObject shieldVisual;

    public BossController Boss => boss;
    public HitFlash HitFlash => hitFlash;
    public GameObject ShieldVisual => shieldVisual;
    public override float Health => boss.Health;
    public override bool IsBoss => true;

    public override void TakeDamage(float amount, bool isBigHit = false) => boss.TakePartnerHit(hitFlash, hitPunch, amount, isBigHit, false);

    public override void TakeBlast(float damage) => boss.TakePartnerHit(hitFlash, hitPunch, damage, true, true);
}
