using System.ComponentModel.DataAnnotations;

namespace FooDiscGolf.Api.Models;

public class Disc
{
    public int Id { get; set; }

    public int PlayerId { get; set; }

    public int DiscCatalogId { get; set; }

    public Player Player { get; set; } = null!;

    public DiscCatalog DiscCatalog { get; set; } = null!;
}