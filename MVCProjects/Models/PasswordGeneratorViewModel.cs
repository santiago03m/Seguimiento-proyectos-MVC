using System.ComponentModel.DataAnnotations;

namespace MVCProjects.Models;

public class PasswordGeneratorViewModel
{
    [Range(6, 32)]
    public int Length { get; set; } = 12;

    public bool IncludeUppercase { get; set; }

    public bool IncludeLowercase { get; set; } = true;

    public bool IncludeNumbers { get; set; } = true;

    public bool IncludeSymbols { get; set; }

    public string? GeneratedPassword { get; set; }
}
