using System.ComponentModel.DataAnnotations;

namespace VolunteerManager.Models;

public class Event
{
    public int Id { get; set; }

    // Nullable: if null, this is a standalone (non-series) event
    public int? EventSeriesId { get; set; }

    [MaxLength(20)]
    public string? EventNumber { get; set; }

    [Required(ErrorMessage = "Event name is required.")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Event day is required.")]
    [MaxLength(50)]
    public string? Day { get; set; }

    [Required(ErrorMessage = "Event date is required.")]
    public DateTime EventDate { get; set; } = DateTime.Today;

    public TimeSpan? StartTime { get; set; }

    public TimeSpan? EndTime { get; set; }

    [MaxLength(200)]
    public string? Location { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    public int? VolunteersNeeded { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public EventSeries? EventSeries { get; set; }
    public ICollection<EventAssignment> Assignments { get; set; } = new List<EventAssignment>();

    // Computed
    public string DisplayName => EventNumber != null ? $"#{EventNumber} – {Name}" : Name;

    public string FormattedDate => EventDate.ToString("MMM dd, yyyy");

    public string FormattedTime
    {
        get
        {
            if (StartTime == null) return "TBD";
            var start = DateTime.Today.Add(StartTime.Value).ToString("h:mm tt");
            if (EndTime == null) return start;
            var end = DateTime.Today.Add(EndTime.Value).ToString("h:mm tt");
            return $"{start} – {end}";
        }
    }
}
