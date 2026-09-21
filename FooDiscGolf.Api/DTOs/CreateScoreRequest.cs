using System.ComponentModel.DataAnnotations;

namespace FooDiscGolf.Api.DTOs;

public class CreateScoreRequest
{
    [Required]
    public int HoleId { get; set; }

    [Range(1, 20)]
    public int Throws { get; set; }
}
