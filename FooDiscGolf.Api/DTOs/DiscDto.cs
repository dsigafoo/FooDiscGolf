namespace FooDiscGolf.Api.DTOs;

public class DiscDto
{
    public int Id { get; set; }

    public int PlayerId { get; set; }

    public int DiscCatalogId { get; set; }

    public string Manufacturer { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public decimal Speed { get; set; }
    public decimal Glide { get; set; }
    public decimal Turn { get; set; }
    public decimal Fade { get; set; }
}
