using System.ComponentModel.DataAnnotations;

namespace VolunteerManager.Models;

public class EventAssignment
{
    public int Id { get; set; }

    public int EventId { get; set; }

    public int PersonId { get; set; }

    [MaxLength(100)]
    public string? Role { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public AssignmentStatus Status { get; set; } = AssignmentStatus.Confirmed;

    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Event Event { get; set; } = null!;
    public Person Person { get; set; } = null!;
}

public enum AssignmentStatus
{
    Pending,
    Confirmed,
    Declined,
    NoShow
}
