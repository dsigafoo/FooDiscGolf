namespace FooDiscGolf.Web.Models;

public class DiscCatalogDetailModel
{
    public int Id { get; set; }

    public string Manufacturer { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public decimal Speed { get; set; }

    public decimal Glide { get; set; }

    public decimal Turn { get; set; }

    public decimal Fade { get; set; }

    public string Stability { get; set; } = string.Empty;

    public string? Link { get; set; }

    public string? Pic { get; set; }
}