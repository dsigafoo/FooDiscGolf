using System.ComponentModel.DataAnnotations;

namespace FooDiscGolf.Api.Models;

public class Course
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Location { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(1, 36)]
    public int NumberOfHoles { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    // DiscGolfAPI data
    [MaxLength(100)]
    public string? ExternalId { get; set; }

    public double? Latitude { get; set; }

    public double? Longitude { get; set; }

    [MaxLength(500)]
    public string? Website { get; set; }

    // Navigation property
    public ICollection<Hole> Holes { get; set; } = new List<Hole>();
}