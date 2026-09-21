namespace FooDiscGolf.Api.DTOs;

public class CourseApiResponse
{
    public string SchemaVersion { get; set; } = string.Empty;

    public DateTime GeneratedAt { get; set; }

    public string Attribution { get; set; } = string.Empty;

    public bool AttributionRequired { get; set; }

    public string License { get; set; } = string.Empty;

    public string LicenseUrl { get; set; } = string.Empty;

    public string TermsUrl { get; set; } = string.Empty;

    public string NoWarranty { get; set; } = string.Empty;

    public CourseApiMeta? Meta { get; set; }

    public int Count { get; set; }

    public List<CourseApiCourse> Courses { get; set; } = new();
}
