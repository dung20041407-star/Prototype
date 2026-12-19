using System;
using System.Collections.Generic;
using UnityEngine;

public class PackAnchor : MonoBehaviour
{
    private readonly HashSet<PackMember> members = new();

    public IReadOnlyCollection<PackMember> Members => members;
    public int MemberCount => members.Count;

    // Thông báo cho PackSpawner khi Pack không còn thành viên.
    public event Action<PackAnchor> OnBecameEmpty;

    private bool hasRegisteredMembers;
    private bool emptyNotificationSent;

    public void RegisterMember(PackMember member)
    {
        if (member == null)
            return;

        if (!members.Add(member))
            return;

        hasRegisteredMembers = true;
        emptyNotificationSent = false;

        Debug.Log(
            $"[PackAnchor] Registered {member.name}. " +
            $"Total Members: {members.Count}",
            this
        );
    }

    public void UnregisterMember(PackMember member)
    {
        if (ReferenceEquals(member, null))
            return;

        if (!members.Remove(member))
            return;

        Debug.Log(
            $"[PackAnchor] Member removed. " +
            $"Remaining Members: {members.Count}",
            this
        );

        // Chỉ thông báo khi đã từng có thành viên
        // và thành viên cuối cùng vừa bị loại bỏ.
        if (hasRegisteredMembers &&
            members.Count == 0 &&
            !emptyNotificationSent)
        {
            emptyNotificationSent = true;

            Debug.Log(
                "[PackAnchor] All members have been removed!",
                this
            );

            OnBecameEmpty?.Invoke(this);
        }
    }

    public bool ContainsMember(PackMember member)
    {
        return member != null && members.Contains(member);
    }
}