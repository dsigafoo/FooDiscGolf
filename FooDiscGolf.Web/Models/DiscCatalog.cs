namespace FooDiscGolf.Web.Models;

public class DiscCatalog
{
    public int Id { get; set; }

    public string Manufacturer { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public decimal Speed { get; set; }
    public decimal Glide { get; set; }
    public decimal Turn { get; set; }
    public decimal Fade { get; set; }

}
