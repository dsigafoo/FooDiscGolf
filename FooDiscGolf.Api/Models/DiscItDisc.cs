namespace FooDiscGolf.Api.Models;

public class DiscItDisc
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Brand { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string Speed { get; set; } = string.Empty;

    public string Glide { get; set; } = string.Empty;

    public string Turn { get; set; } = string.Empty;

    public string Fade { get; set; } = string.Empty;

    public string Stability { get; set; } = string.Empty;

    public string? Link { get; set; }

    public string? Pic { get; set; }
}