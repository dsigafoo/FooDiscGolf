namespace FooDiscGolf.Api.DTOs;

public class RoundDto
{
    public int Id { get; set; }

    public int PlayerId { get; set; }

    public string PlayerName { get; set; } = string.Empty;

    public int CourseId { get; set; }

    public string CourseName { get; set; } = string.Empty;

    public int NumberOfHoles { get; set; }

    public DateTime? StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public int HolesPlayed { get; set; }

    public DateTime PlayedDate { get; set; }

    public bool IsCompleted { get; set; }

    public int TotalThrows { get; set; }

    public int TotalPar { get; set; }

    public int ScoreRelativeToPar { get; set; }
}