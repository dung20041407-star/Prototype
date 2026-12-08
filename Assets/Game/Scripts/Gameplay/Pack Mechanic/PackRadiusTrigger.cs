using UnityEngine;

public class PackRadiusTrigger : MonoBehaviour
{
    public enum RadiusType
    {
        ReturnStart,
        ReturnStop
    }

    [SerializeField] private RadiusType radiusType;

    private PackAnchor packAnchor;

    private void Awake()
    {
        packAnchor = GetComponentInParent<PackAnchor>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!TryGetPackMember(other, out PackMember member))
            return;

        if (radiusType == RadiusType.ReturnStart)
        {
            // Enemy đi vào Outer Radius.
            member.SetOutside(false);
        }
        else if (radiusType == RadiusType.ReturnStop)
        {
            // Enemy đi vào Inner Radius.
            member.CompleteReturn();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (radiusType != RadiusType.ReturnStart)
            return;

        if (!TryGetPackMember(other, out PackMember member))
            return;

        // Enemy đi ra ngoài Outer Radius.
        member.SetOutside(true);
    }

    private bool TryGetPackMember(
        Collider2D other,
        out PackMember member)
    {
        member = other.GetComponentInParent<PackMember>();

        if (member == null)
            return false;

        // Chỉ nhận Enemy thuộc PackAnchor này.
        if (member.AssignedPack != packAnchor)
            return false;

        // Chỉ sử dụng Collider vật lý chính của Enemy.
        if (member.PackCollider != other)
            return false;

        return true;
    }
}
