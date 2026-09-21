namespace FooDiscGolf.Api.DTOs;

public class UpdateScoreRequest
{
    public int HoleId { get; set; }

    public int Throws { get; set; }
}