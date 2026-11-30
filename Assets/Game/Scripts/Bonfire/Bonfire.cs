using UnityEngine;

public class Bonfire : MonoBehaviour
{
    private Movement movement;
    [SerializeField] private Animator animator;

    private float burnDuration = 60f;

    private static readonly int IsLit = Animator.StringToHash("isLit");

    private bool isLit;
    private float burnTimer;
    private bool wasResting;

    private void Awake()
    {
        movement = FindFirstObjectByType<Movement>();
        isLit = false;
    }
    private void Update()
    {
        bool isResting = movement.IsResting;

        if (isResting)
        {
            isLit = true;
            burnTimer = burnDuration;
        }
        else if (wasResting && isLit)
        {
            burnTimer = burnDuration;
        }
        if (!isResting && isLit)
        {
            burnTimer -= Time.deltaTime;

            if (burnTimer <= 0f)
                isLit = false;
        }
        wasResting = isResting;
        animator.SetBool(IsLit, isLit);
    }
}
