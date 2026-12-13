using UnityEngine;

[RequireComponent(typeof(CreatureIdentity))]
public class PackMember : MonoBehaviour
{
    [Header("Pack Settings")]
    [SerializeField] private PackAnchor packAnchor;
    [SerializeField] private Collider2D packCollider;

    [Header("Pack Status")]
    [SerializeField] private bool isOutside;
    [SerializeField] private bool needsToReturn;

    public PackAnchor AssignedPack => packAnchor;
    public Collider2D PackCollider => packCollider;

    public bool IsOutside => isOutside;
    public bool NeedsToReturn => needsToReturn;

    private void Awake()
    {
        if (packCollider == null)
            packCollider = GetComponent<Collider2D>();

        if (packAnchor != null)
            packAnchor.RegisterMember(this);
    }

    private void Start()
    {
        if (packAnchor == null)
        {
            Debug.LogWarning(
                $"{name}: No PackAnchor assigned!",
                this
            );
        }
    }

    public void AssignPackAnchor(PackAnchor newPackAnchor)
    {
        if (packAnchor == newPackAnchor)
            return;

        if (packAnchor != null)
            packAnchor.UnregisterMember(this);

        packAnchor = newPackAnchor;

        if (packAnchor != null)
            packAnchor.RegisterMember(this);
    }

    public void SetOutside(bool value)
    {
        isOutside = value;

        if (value)
            needsToReturn = true;
    }

    public void CompleteReturn()
    {
        needsToReturn = false;
    }

    private void OnDestroy()
    {
        if (packAnchor != null)
            packAnchor.UnregisterMember(this);
    }
}
