using System.ComponentModel.DataAnnotations;

namespace FooDiscGolf.Api.Models;

public class DiscCatalog
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Manufacturer { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Category { get; set; } = string.Empty;

    [Range(1, 15)]
    public decimal Speed { get; set; }

    [Range(1, 7)]
    public decimal Glide { get; set; }

    [Range(-5, 5)]
    public decimal Turn { get; set; }

    [Range(0, 5)]
    public decimal Fade { get; set; }

    public string Stability { get; set; } = string.Empty;

    public string? Link { get; set; }

    public string? Pic { get; set; }
}