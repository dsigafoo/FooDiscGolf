using System.ComponentModel.DataAnnotations;

namespace FooDiscGolf.Api.Models;

public class Hole
{
    public int Id { get; set; }

    public int CourseId { get; set; }

    [Range(1, 36)]
    public int HoleNumber { get; set; }

    [Range(1, 10)]
    public int Par { get; set; }

    [Range(1, 1000)]
    public int Distance { get; set; }

    // Navigation property
    public Course Course { get; set; } = null!;
}