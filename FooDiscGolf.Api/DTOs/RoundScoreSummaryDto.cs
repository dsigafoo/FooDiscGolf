namespace FooDiscGolf.Api.DTOs;

public class RoundScoreSummaryDto
{
    public int RoundId { get; set; }

    public int TotalThrows { get; set; }

    public int TotalPar { get; set; }

    public int ScoreRelativeToPar => TotalThrows - TotalPar;

    public int HolesCompleted { get; set; }

    public int TotalHoles { get; set; }
    public bool IsCompleted { get; set; }

    public List<ScoreDto> Scores { get; set; } = new();
}
