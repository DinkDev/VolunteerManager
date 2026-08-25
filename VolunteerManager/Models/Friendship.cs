using System.ComponentModel.DataAnnotations;

namespace VolunteerManager.Models;

/// <summary>
/// A one-way grant: OwnerUser adds FriendPerson as a friend. Friendship alone
/// grants no access — it's just a connection. When <see cref="IsTrusted"/> is
/// set, FriendPerson (or whoever manages/is linked to them, if they have no
/// login of their own) may change OwnerUser's own volunteer assignments.
/// No acceptance is required to take effect; instead the grantee is shown a
/// notification the next time they log in (<see cref="NotifiedAt"/> is null
/// until that notice has been shown).
/// </summary>
public class Friendship
{
    public int Id { get; set; }

    // The User who added the friend and who owns the trust being granted.
    public int OwnerUserId { get; set; }
    public User OwnerUser { get; set; } = null!;

    // The Person being added as a friend. May or may not have their own login
    // (LinkedUserId) — if not, their manager (ManagedByUserId) is the one who
    // actually acts on the trust grant.
    public int FriendPersonId { get; set; }
    public Person FriendPerson { get; set; } = null!;

    // Trusted friends may change OwnerUser's volunteer assignments.
    // Being a friend does not imply trust — this is toggled independently.
    public bool IsTrusted { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Set/refreshed whenever IsTrusted flips true, so "trust granted" notices
    // can be re-shown if trust is revoked and later re-granted.
    public DateTime? TrustGrantedAt { get; set; }

    // Null until the grantee has been shown the "you've been granted trust"
    // notice at login. Only meaningful once FriendPerson has a LinkedUserId
    // to actually log in with.
    public DateTime? NotifiedAt { get; set; }
}
