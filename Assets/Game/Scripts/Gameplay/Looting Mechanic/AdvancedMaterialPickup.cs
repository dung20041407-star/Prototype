using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class AdvancedMaterialPickup : MonoBehaviour
{
    private AdvancedMaterialSO materialData;
    private int amount;

    private bool isCollected;

    private void Awake()
    {
        Collider2D pickupCollider = GetComponent<Collider2D>();
        pickupCollider.isTrigger = true;
    }

    public void Initialize(
        AdvancedMaterialSO data,
        int pickupAmount)
    {
        materialData = data;
        amount = pickupAmount;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryCollect(other);
    }

    private void TryCollect(Collider2D other)
    {
        if (isCollected)
            return;

        CreatureIdentity playerIdentity =
            other.GetComponent<CreatureIdentity>();

        if (playerIdentity == null)
            return;

        PlayerLootCollector collector =
            playerIdentity.GetComponent<PlayerLootCollector>();

        if (collector == null)
            return;

        bool collected = collector.CollectAdvancedMaterial(
            playerIdentity,
            materialData,
            amount
        );

        if (!collected)
            return;

        isCollected = true;
        Destroy(gameObject);
    }
}