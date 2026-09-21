using System.ComponentModel.DataAnnotations;

namespace FooDiscGolf.Api.Models;

public class Round
{
    public int Id { get; set; }

    public int PlayerId { get; set; }

    public int CourseId { get; set; }

    public DateTime PlayedDate { get; set; }

    public bool IsCompleted { get; set; } = false;

    public DateTime? StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public int HolesPlayed { get; set; }

    // Navigation properties
    public Player Player { get; set; } = null!;

    public Course Course { get; set; } = null!;

    public ICollection<Score> Scores { get; set; } = new List<Score>();
}