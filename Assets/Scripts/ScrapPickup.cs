using UnityEngine;

public class ScrapPickup : MonoBehaviour
{
    public int baseScrapValue = 1;

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerManager player))
        {
            int finalScrapValue = baseScrapValue;

            if (GameDataManager.Instance != null)
            {
                finalScrapValue += SanctuaryRules.PickupBonus(GameDataManager.Instance.gameData.scrapScavengingLevel);
            }

            player.AddScrap(finalScrapValue);
            AudioManager.Play(SoundId.ScrapPickup);
            PoolManager.Release(gameObject);
        }
    }
}
