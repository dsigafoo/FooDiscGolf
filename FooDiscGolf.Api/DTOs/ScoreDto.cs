namespace FooDiscGolf.Api.DTOs;

public class ScoreDto
{
    public int Id { get; set; }

    public int RoundId { get; set; }

    public int HoleId { get; set; }

    public int HoleNumber { get; set; }

    public int Par { get; set; }

    public int Distance { get; set; }

    public int Throws { get; set; }
}