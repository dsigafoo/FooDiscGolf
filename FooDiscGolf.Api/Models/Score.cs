using System.ComponentModel.DataAnnotations;

namespace FooDiscGolf.Api.Models;

public class Score
{
    public int Id { get; set; }

    public int RoundId { get; set; }

    public int HoleId { get; set; }

    [Range(1, 20)]
    public int Throws { get; set; }

    // Navigation properties
    public Round Round { get; set; } = null!;

    public Hole Hole { get; set; } = null!;
}