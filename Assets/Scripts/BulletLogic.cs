using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BulletLogic : MonoBehaviour
{
    [Header("Stats")]
    public float moveSpeed = 30f;
    public float lifetime = 2f;
    public float damage;

    private Rigidbody rb;
    private float despawnTime;

    // One bullet can overlap two targets in the same physics step. Only the first counts.
    private bool isSpent;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Runs on every shot, because bullets are pooled.
    void OnEnable()
    {
        isSpent = false;
        despawnTime = Time.time + lifetime;
        rb.linearVelocity = transform.forward * moveSpeed;
    }

    void Update()
    {
        if (Time.time >= despawnTime) Despawn();
    }

    void OnTriggerEnter(Collider other)
    {
        if (isSpent) return;

        if (other.TryGetComponent(out ZombieLogic zombie))
        {
            zombie.TakeDamage(damage);
            Despawn();
        }
        else if (other.TryGetComponent(out Gate gate))
        {
            gate.TakeShot();
            Despawn();
        }
    }

    private void Despawn()
    {
        isSpent = true;
        PoolManager.Release(gameObject);
    }
}
