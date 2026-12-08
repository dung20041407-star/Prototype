using System.Collections.Generic;
using UnityEngine;

public class PackAnchor : MonoBehaviour
{
    private readonly HashSet<PackMember> members = new();

    public IReadOnlyCollection<PackMember> Members => members;
    public int MemberCount => members.Count;

    public void RegisterMember(PackMember member)
    {
        if (member == null)
            return;

        if (members.Add(member))
        {
            Debug.Log(
                $"[PackAnchor] Registered {member.name}. " +
                $"Total Members: {members.Count}",
                this
            );
        }
    }

    public void UnregisterMember(PackMember member)
    {
        if (member == null)
            return;

        members.Remove(member);
    }

    public bool ContainsMember(PackMember member)
    {
        return member != null && members.Contains(member);
    }
}
