using System.ComponentModel.DataAnnotations;

namespace MVCProjects.Models;

public class Reservation
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string ClientName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string ServiceName { get; set; } = string.Empty;

    [Required]
    public DateTime Date { get; set; } = DateTime.Today;

    public bool IsConfirmed { get; set; }
}
