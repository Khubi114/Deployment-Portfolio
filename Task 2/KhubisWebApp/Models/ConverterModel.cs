using System.ComponentModel.DataAnnotations;

namespace KhubisWebApp.Models;

/// <summary>
/// Model for the unit converter form — binds user input and holds the conversion result.
/// </summary>
public class ConverterModel
{
    [Required]
    public string Category { get; set; } = "temperature";

    [Required]
    [Range(-1e9, 1e9, ErrorMessage = "Please enter a valid number.")]
    public double Value { get; set; }

    [Required]
    public string FromUnit { get; set; } = "celsius";

    public string? Result { get; set; }
}
