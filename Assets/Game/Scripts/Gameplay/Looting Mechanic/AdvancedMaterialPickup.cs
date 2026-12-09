using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class AdvancedMaterialPickup : MonoBehaviour
{
    private AdvancedMaterialSO materialData;
    private int amount;

    private bool isCollected;

    private Collider2D pickupCollider;

    private void Awake()
    {
        pickupCollider = GetComponent<Collider2D>();
        pickupCollider.isTrigger = true;
        pickupCollider.enabled = false;
    }

    public void Initialize(
        AdvancedMaterialSO data,
        int pickupAmount,
        Vector3 targetPosition,
        float dropDuration)
    {
        materialData = data;
        amount = pickupAmount;

        StartCoroutine(DropAnimation(targetPosition, dropDuration));
    }

    private IEnumerator DropAnimation(
        Vector3 targetPosition,
        float duration)
    {
        Vector3 startPosition = transform.position;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsedTime / duration);

            transform.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                progress
            );

            yield return null;
        }

        transform.position = targetPosition;

        // Chỉ cho phép nhặt sau khi vật phẩm đến đích.
        pickupCollider.enabled = true;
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