using System.Collections;
using UnityEngine;

public class EnemyKnockDownInteraction : MonoBehaviour
{
    [SerializeField] private CreatureIdentity creatureIdentity;
    [Header("Bubble References")]
    [SerializeField] private Transform captureBubble;
    [SerializeField] private Transform killBubble;

    [SerializeField] private Collider2D captureCollider;
    [SerializeField] private Collider2D killCollider;

    [Header("Animation Settings")]
    [SerializeField] private float animationDuration = 0.2f;

    [Header("Enemy Reference")]
    [SerializeField] private EnemyHealthAndStability enemyHealth;

    private Vector3 captureOriginalScale;
    private Vector3 killOriginalScale;

    private Coroutine scaleCoroutine;

    private bool isVisible;
    private bool canInteract;
    private bool hasSelected;

    private void Awake()
    {
        if (creatureIdentity == null)
            creatureIdentity = GetComponentInParent<CreatureIdentity>();
        // Automatically find child objects if references are not assigned.
        if (captureBubble == null)
            captureBubble = transform.Find("Capture");

        if (killBubble == null)
            killBubble = transform.Find("Kill");

        // Automatically find colliders.
        if (captureBubble != null)
        {
            if (captureCollider == null)
                captureCollider = captureBubble.GetComponent<Collider2D>();

            captureOriginalScale = captureBubble.localScale;
            captureBubble.localScale = Vector3.zero;
        }

        if (killBubble != null)
        {
            if (killCollider == null)
                killCollider = killBubble.GetComponent<Collider2D>();

            killOriginalScale = killBubble.localScale;
            killBubble.localScale = Vector3.zero;
        }

        if (enemyHealth == null)
            enemyHealth = GetComponentInParent<EnemyHealthAndStability>();

        SetCollidersEnabled(false);

        isVisible = false;
        canInteract = false;
        hasSelected = false;
    }

    public void Show()
    {
        if (isVisible || captureBubble == null || killBubble == null)
            return;

        isVisible = true;
        canInteract = false;
        hasSelected = false;

        StartScaleAnimation(true);
    }

    public void Hide()
    {
        if (!isVisible)
            return;

        isVisible = false;
        canInteract = false;

        SetCollidersEnabled(false);

        StartScaleAnimation(false);
    }

    private void StartScaleAnimation(bool show)
    {
        if (scaleCoroutine != null)
        {
            StopCoroutine(scaleCoroutine);
        }

        scaleCoroutine = StartCoroutine(ScaleAnimation(show));
    }

    private IEnumerator ScaleAnimation(bool show)
    {
        Vector3 captureStartScale = captureBubble.localScale;
        Vector3 killStartScale = killBubble.localScale;

        Vector3 captureTargetScale = show
            ? captureOriginalScale
            : Vector3.zero;

        Vector3 killTargetScale = show
            ? killOriginalScale
            : Vector3.zero;

        float elapsedTime = 0f;

        while (elapsedTime < animationDuration)
        {
            elapsedTime += Time.deltaTime;

            float progress = animationDuration > 0f
                ? Mathf.Clamp01(elapsedTime / animationDuration)
                : 1f;

            captureBubble.localScale = Vector3.Lerp(
                captureStartScale,
                captureTargetScale,
                progress
            );

            killBubble.localScale = Vector3.Lerp(
                killStartScale,
                killTargetScale,
                progress
            );

            yield return null;
        }

        captureBubble.localScale = captureTargetScale;
        killBubble.localScale = killTargetScale;

        if (show && isVisible)
        {
            SetCollidersEnabled(true);
            canInteract = true;
        }

        scaleCoroutine = null;
    }

    private void SetCollidersEnabled(bool value)
    {
        if (captureCollider != null)
            captureCollider.enabled = value;

        if (killCollider != null)
            killCollider.enabled = value;
    }

    public bool TryInteract(Collider2D hit)
    {
        if (!canInteract || !isVisible || hasSelected || hit == null)
            return false;

        if (IsFromBubble(hit, captureBubble))
        {
            SelectCapture();
            return true;
        }

        if (IsFromBubble(hit, killBubble))
        {
            SelectKill();
            return true;
        }

        return false;
    }

    private bool IsFromBubble(Collider2D hit, Transform bubble)
    {
        return bubble != null &&
               (hit.transform == bubble ||
                hit.transform.IsChildOf(bubble));
    }

    private void SelectCapture()
    {
        if (hasSelected)
            return;

        if (enemyHealth == null || creatureIdentity == null)
        {
            Debug.LogError("Missing EnemyHealth or CreatureIdentity!");
            return;
        }

        if (enemyHealth.IsDead || !enemyHealth.IsKnockedDown)
            return;

        if (SaveSystem.Instance == null)
        {
            Debug.LogError("SaveSystem.Instance is null!");
            return;
        }

        // 1. Identify the creature species.
        CreatureSpecies species = creatureIdentity.Species;

        // 2. Find the corresponding CreatureSO.
        CreatureSO creatureData = SaveSystem.Instance.GetCreatureSO(species);

        if (creatureData == null)
            return;

        // 3. Get current HP at the moment of capture.
        int currentHp = enemyHealth.CurrentHp;

        // 4. Add creature to Backpack.
        bool added = SaveSystem.Instance.AddCreatureToBackpack(
            creatureData,
            currentHp
        );

        if (!added)
        {
            Debug.LogWarning("Capture failed. Backpack is full.");
            return;
        }

        // 5. Capture succeeded.
        hasSelected = true;

        Debug.Log(
            $"Captured {species}. " +
            $"HP: {currentHp}. " +
            $"Creature ID: {creatureData._ID}"
        );

        Hide();

        // 6. Remove the enemy from the world.
        enemyHealth.Capture();
    }

    private void SelectKill()
    {
        if (hasSelected)
            return;

        hasSelected = true;

        Debug.Log("Player selected Kill.");

        Hide();

        if (enemyHealth != null)
        {
            enemyHealth.Kill();
        }
    }
}
