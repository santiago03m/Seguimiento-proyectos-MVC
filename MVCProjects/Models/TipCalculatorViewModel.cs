using System.ComponentModel.DataAnnotations;

namespace MVCProjects.Models;

public class TipCalculatorViewModel
{
    [Required]
    [Range(0.01, 1000000)]
    public decimal BillAmount { get; set; }

    [Required]
    [Range(0.01, 100)]
    public decimal TipPercentage { get; set; }

    public decimal TipAmount { get; set; }

    public decimal TotalAmount { get; set; }
}
