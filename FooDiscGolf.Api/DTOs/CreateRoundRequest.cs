using System.ComponentModel.DataAnnotations;

namespace FooDiscGolf.Api.DTOs;

public class CreateRoundRequest
{
    [Required]
    public int PlayerId { get; set; }

    [Required]
    public int CourseId { get; set; }

    [Required]
    public DateTime PlayedDate { get; set; }
}