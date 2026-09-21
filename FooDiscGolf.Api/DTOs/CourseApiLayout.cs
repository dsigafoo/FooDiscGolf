namespace FooDiscGolf.Api.DTOs;

public class CourseApiLayout
{
    public string Id { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public int Holes { get; set; }

    public int? ParTotal { get; set; }

    public double? LengthMeters { get; set; }

    public double ConfidenceScore { get; set; }

    public string VerificationStrength { get; set; } = string.Empty;

    public DateTime? LastVerifiedAt { get; set; }
}
