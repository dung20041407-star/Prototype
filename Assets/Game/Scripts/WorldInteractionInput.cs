using UnityEngine;

public class WorldInteractionInput : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask interactionLayer;

    public bool TryInteract(Vector2 screenPosition)
    {
        Vector2 worldPosition =
            mainCamera.ScreenToWorldPoint(screenPosition);

        Collider2D hit = Physics2D.OverlapPoint(
            worldPosition,
            interactionLayer
        );

        if (hit == null)
            return false;

        // Check enemy knockdown interaction first.
        EnemyKnockDownInteraction knockdownInteraction =
            hit.GetComponentInParent<EnemyKnockDownInteraction>();

        if (knockdownInteraction != null)
        {
            return knockdownInteraction.TryInteract(hit);
        }

        // Existing interaction system.
        InteractionBubble bubble =
            hit.GetComponent<InteractionBubble>();

        if (bubble == null)
            return false;

        bubble.Interact();

        return true;
    }
}
