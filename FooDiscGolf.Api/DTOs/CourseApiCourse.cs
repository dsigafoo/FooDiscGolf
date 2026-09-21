namespace FooDiscGolf.Api.DTOs;

public class CourseApiCourse
{
    public string Id { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public double Lat { get; set; }

    public double Lon { get; set; }

    public string CountryCode { get; set; } = string.Empty;

    public string RegionCode { get; set; } = string.Empty;

    public string Locality { get; set; } = string.Empty;

    public string? Website { get; set; }

    public string? OperatorName { get; set; }

    public int? Holes { get; set; }

    public string ExistenceStatus { get; set; } = string.Empty;

    public string OperationalStatus { get; set; } = string.Empty;

    public string AccessModel { get; set; } = string.Empty;

    public string ConditionStatus { get; set; } = string.Empty;

    public string ListingStatus { get; set; } = string.Empty;

    public double ConfidenceScore { get; set; }

    public string VerificationStrength { get; set; } = string.Empty;

    public DateTime? LastVerifiedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public CourseApiLayout? PrimaryLayout { get; set; }

    public object? Attributes { get; set; }
}
