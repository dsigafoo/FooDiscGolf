namespace FooDiscGolf.Api.DTOs;

public class CourseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int NumberOfHoles { get; set; }
    public DateTime CreatedDate { get; set; }
}