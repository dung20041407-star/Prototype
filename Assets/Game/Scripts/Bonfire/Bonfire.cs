using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Bonfire : MonoBehaviour
{
    private Movement movement;
    [SerializeField] private Animator animator;
    [SerializeField] private Light2D fireLight;

    private float burnDuration = 60f;

    private static readonly int IsLit = Animator.StringToHash("isLit");

    private bool isLit;
    private float burnTimer;
    private bool wasResting;

    private void Awake()
    {
        movement = FindFirstObjectByType<Movement>();
        isLit = false;
        if (fireLight) fireLight.enabled = false;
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
        if (fireLight && fireLight.enabled != isLit)
            fireLight.enabled = isLit;
    }
}
