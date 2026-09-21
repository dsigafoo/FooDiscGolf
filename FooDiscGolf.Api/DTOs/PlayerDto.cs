namespace FooDiscGolf.Api.DTOs;

public class PlayerDto
{
    public int Id { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public int Rating { get; set; }

    public DateTime CreatedDate { get; set; }
}