using System.ComponentModel.DataAnnotations;

namespace VolunteerManager.Models;

public class EventSeries
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Series name is required.")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [MaxLength(200)]
    public string? Location { get; set; }

    [MaxLength(100)]
    public string? Organizer { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Event> Events { get; set; } = new List<Event>();
}
