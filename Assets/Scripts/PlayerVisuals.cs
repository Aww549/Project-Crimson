using UnityEngine;
using System.Collections.Generic;

public class PlayerVisuals : MonoBehaviour
{
    private const float FLASH_DURATION = 0.08f;
    private static readonly Vector3 MUZZLE_OFFSET = new Vector3(0f, 1.5f, 1f);

    private struct Flash
    {
        public GameObject instance;
        public float endTime;
    }

    [Header("Visual Settings")]
    public GameObject survivorPrefab;
    public GameObject muzzleFlashPrefab;
    public int maxVisualSurvivors = 20;

    [Header("Formation Settings")]
    public int survivorsPerRow = 5;
    public float rowSpacing = 2.0f;
    public float positionSpacing = 1.5f;

    private readonly List<Transform> visualSurvivors = new List<Transform>();
    private readonly Queue<Flash> activeFlashes = new Queue<Flash>();

    void Update()
    {
        // Every flash lasts equally long, so the oldest is always first.
        while (activeFlashes.Count > 0 && Time.time >= activeFlashes.Peek().endTime)
        {
            PoolManager.Release(activeFlashes.Dequeue().instance);
        }
    }

    public void AddVisualSurvivor()
    {
        if (visualSurvivors.Count >= maxVisualSurvivors)
        {
            return;
        }

        int currentCount = visualSurvivors.Count;
        int rowIndex = currentCount / survivorsPerRow;
        int columnIndex = currentCount % survivorsPerRow;

        // Simple grid formation behind the player, and behind the Specialists if there are any.
        float xPos = (columnIndex - (survivorsPerRow - 1) * 0.5f) * positionSpacing;
        float zPos = -(rowIndex + 1) * rowSpacing - SpecialistSquad.Instance.FormationDepth;

        // Spawn the survivor as a child of this object.
        GameObject newSurvivor = Instantiate(survivorPrefab, transform);
        newSurvivor.transform.localPosition = new Vector3(xPos, 0, zPos);

        visualSurvivors.Add(newSurvivor.transform);
    }

    public void TriggerMuzzleFlash()
    {
        if (visualSurvivors.Count == 0 || muzzleFlashPrefab == null) return;

        Transform shooter = visualSurvivors[Random.Range(0, visualSurvivors.Count)];
        GameObject flash = PoolManager.Instance.Spawn(muzzleFlashPrefab, shooter.TransformPoint(MUZZLE_OFFSET), shooter.rotation);
        activeFlashes.Enqueue(new Flash { instance = flash, endTime = Time.time + FLASH_DURATION });
    }
}
