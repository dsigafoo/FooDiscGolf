namespace FooDiscGolf.Web.Models;

public class RoundScoreSummary
{
    public int RoundId { get; set; }
    public int TotalThrows { get; set; }
    public int TotalPar { get; set; }
    public int ScoreRelativeToPar { get; set; }
    public int HolesCompleted { get; set; }
    public int TotalHoles { get; set; }
    public bool IsCompleted { get; set; }
    public List<Score> Scores { get; set; } = new();
}