using System.ComponentModel.DataAnnotations;

namespace VolunteerManager.Models;

/// <summary>
/// A login account. A User is always a Person — <see cref="PersonId"/> points at
/// that User's own volunteer profile, created automatically at signup — but a
/// User can also manage or befriend other Person records that have no login.
/// No authentication is wired up yet; PasswordHash is a placeholder for when it is.
/// </summary>
public class User
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? PasswordHash { get; set; }

    // This User's own Person (volunteer profile). Required: every User is a Person.
    public int PersonId { get; set; }
    public Person Person { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    // Other Persons (managed profiles, or Persons who have claimed a login) this User manages.
    public ICollection<Person> ManagedPersons { get; set; } = new List<Person>();

    // Friendships this User has granted to other Persons (this User is the owner/grantor).
    public ICollection<Friendship> Friendships { get; set; } = new List<Friendship>();
}
