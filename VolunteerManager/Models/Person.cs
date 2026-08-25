using System.ComponentModel.DataAnnotations;

namespace VolunteerManager.Models;

/// <summary>
/// A volunteer profile: name, contact info, and event history. Every Person is
/// looked after by a User (<see cref="ManagedByUserId"/>) — usually themselves,
/// once they have their own login — but a Person can exist without ever having
/// a login of their own (e.g. a managed child or friend added by someone else).
/// </summary>
public class Person
{
    public int Id { get; set; }

    [Required(ErrorMessage = "First name is required.")]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    // Optional: a managed Person (e.g. a child) may not have their own contact info.
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    [MaxLength(200)]
    public string? Email { get; set; }

    [Phone(ErrorMessage = "Invalid phone number.")]
    [MaxLength(20)]
    public string? CellPhone { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // The User currently responsible for this Person's profile and sign-ups.
    // Nullable only to allow the bootstrap step of creating a User's own Person
    // record before the User row exists; every Person should have this set in
    // practice. Ownership transfers here when a claim is approved or a manager
    // hands the record off.
    public int? ManagedByUserId { get; set; }
    public User? ManagedByUser { get; set; }

    // Set once this Person claims their own login. Distinct from ManagedByUserId
    // so a Person can be reassigned to a different manager later while still
    // remembering which User account they originally linked to, if ever.
    public int? LinkedUserId { get; set; }
    public User? LinkedUser { get; set; }

    // Navigation
    public ICollection<EventAssignment> Assignments { get; set; } = new List<EventAssignment>();

    // Friendships where this Person is the friend being granted access
    // (i.e. rows in Friendship.FriendPersonId).
    public ICollection<Friendship> FriendOf { get; set; } = new List<Friendship>();

    // Computed
    public string FullName => $"{FirstName} {LastName}";
}
