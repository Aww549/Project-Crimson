using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

/// <summary>
/// Reuses bullets, zombies, gates and pickups for the length of one highway scene.
/// Pooled scripts reset themselves in OnEnable, which runs once per spawn, after positioning.
/// </summary>
[DefaultExecutionOrder(-100)]
public class PoolManager : MonoBehaviour
{
    [Serializable]
    public struct Prewarm
    {
        public GameObject prefab;
        public int count;
    }

    public static PoolManager Instance { get; private set; }

    [SerializeField] private Prewarm[] prewarm;

    private readonly Dictionary<GameObject, ObjectPool<GameObject>> poolsByPrefab = new Dictionary<GameObject, ObjectPool<GameObject>>();
    private readonly Dictionary<GameObject, ObjectPool<GameObject>> poolsByInstance = new Dictionary<GameObject, ObjectPool<GameObject>>();
    private Transform inactiveRoot;

    /// <summary>Every pooled object in existence, in use or not.</summary>
    public int TotalCreated => poolsByInstance.Count;

    void Awake()
    {
        Instance = this;

        // Instantiating under an inactive parent delays OnEnable until the object is actually spawned.
        inactiveRoot = new GameObject("PoolFactory").transform;
        inactiveRoot.SetParent(transform);
        inactiveRoot.gameObject.SetActive(false);

        var warmed = new List<GameObject>();
        foreach (Prewarm entry in prewarm)
        {
            if (entry.prefab == null) continue;

            ObjectPool<GameObject> pool = GetPool(entry.prefab);
            for (int i = 0; i < entry.count; i++) warmed.Add(pool.Get());
            foreach (GameObject instance in warmed)
            {
                // Activating once runs first-time setup (TextMeshPro's is heavy) now instead of mid-stage.
                instance.SetActive(true);
                instance.SetActive(false);
                pool.Release(instance);
            }
            warmed.Clear();
        }
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        GameObject instance = GetPool(prefab).Get();
        instance.transform.SetPositionAndRotation(position, rotation);
        instance.SetActive(true);
        return instance;
    }

    /// <summary>Returns an object to its pool, or destroys it if it never came from one.</summary>
    public static void Release(GameObject instance)
    {
        if (Instance == null || !Instance.poolsByInstance.TryGetValue(instance, out ObjectPool<GameObject> pool))
        {
            Destroy(instance);
            return;
        }

        // Two triggers can release the same object in one physics step.
        if (!instance.activeSelf) return;

        instance.SetActive(false);
        pool.Release(instance);
    }

    private ObjectPool<GameObject> GetPool(GameObject prefab)
    {
        return poolsByPrefab.TryGetValue(prefab, out ObjectPool<GameObject> pool) ? pool : AddPool(prefab);
    }

    // Separate from GetPool because a method that captures its argument in a lambda allocates on every call.
    private ObjectPool<GameObject> AddPool(GameObject prefab)
    {
        var pool = new ObjectPool<GameObject>(() => Create(prefab), collectionCheck: false);
        poolsByPrefab.Add(prefab, pool);
        return pool;
    }

    private GameObject Create(GameObject prefab)
    {
        GameObject instance = Instantiate(prefab, inactiveRoot);
        instance.SetActive(false);
        instance.transform.SetParent(transform, false);
        poolsByInstance.Add(instance, poolsByPrefab[prefab]);
        return instance;
    }
}
