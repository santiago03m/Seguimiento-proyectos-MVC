using System.ComponentModel.DataAnnotations;

namespace MVCProjects.Models;

public class Event
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    public DateTime EventDate { get; set; } = DateTime.Today;

    public bool ReminderEnabled { get; set; }
}
