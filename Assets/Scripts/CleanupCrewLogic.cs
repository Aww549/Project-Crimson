using UnityEngine;

/// <summary>
/// Follows behind the player and recycles whatever they have passed, zombies included.
/// It never damages the player.
/// </summary>
public class CleanupCrewLogic : MonoBehaviour
{
    public Transform playerTransform;
    public float distanceBehindPlayer = 10f;

    void LateUpdate()
    {
        if (playerTransform != null)
        {
            Vector3 targetPosition = new Vector3(playerTransform.position.x, 0, playerTransform.position.z - distanceBehindPlayer);
            transform.position = targetPosition;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        int objectLayer = other.gameObject.layer;

        if (objectLayer != LayerMask.NameToLayer("Survivor") &&
            objectLayer != LayerMask.NameToLayer("Player") &&
            objectLayer != LayerMask.NameToLayer("PlayerBullet") &&
            objectLayer != LayerMask.NameToLayer("Environment"))
        {
            PoolManager.Release(other.gameObject);
        }
    }
}
