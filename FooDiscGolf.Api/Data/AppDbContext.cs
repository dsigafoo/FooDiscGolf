using FooDiscGolf.Api.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FooDiscGolf.Api.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Player> Players { get; set; }

    public DbSet<Course> Courses { get; set; }

    public DbSet<Hole> Holes { get; set; }

    public DbSet<Round> Rounds { get; set; }

    public DbSet<Score> Scores { get; set; }

    public DbSet<Disc> Discs { get; set; }

    public DbSet<DiscCatalog> DiscCatalog => Set<DiscCatalog>();

    public DbSet<UserApiToken> UserApiTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Player>()
            .HasOne(p => p.ApplicationUser)
            .WithOne(u => u.Player)
            .HasForeignKey<Player>(p => p.ApplicationUserId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Player>()
            .HasIndex(p => p.ApplicationUserId)
            .IsUnique()
            .HasFilter("[ApplicationUserId] IS NOT NULL");

        modelBuilder.Entity<UserApiToken>()
            .HasOne(t => t.ApplicationUser)
            .WithOne(u => u.ApiToken)
            .HasForeignKey<UserApiToken>(t => t.ApplicationUserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserApiToken>()
            .HasIndex(t => t.ApplicationUserId)
            .IsUnique();

        modelBuilder.Entity<Course>()
            .HasIndex(c => c.ExternalId)
            .IsUnique();

        modelBuilder.Entity<DiscCatalog>()
            .Property(d => d.Speed)
            .HasPrecision(4, 2);

        modelBuilder.Entity<DiscCatalog>()
            .Property(d => d.Glide)
            .HasPrecision(4, 2);

        modelBuilder.Entity<DiscCatalog>()
            .Property(d => d.Turn)
            .HasPrecision(4, 2);

        modelBuilder.Entity<DiscCatalog>()
            .Property(d => d.Fade)
            .HasPrecision(4, 2);

        modelBuilder.Entity<DiscCatalog>()
            .HasIndex(d => new { d.Manufacturer, d.Name })
            .IsUnique();

        modelBuilder.Entity<Disc>()
            .HasOne(d => d.DiscCatalog)
            .WithMany()
            .HasForeignKey(d => d.DiscCatalogId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Disc>()
            .HasOne(d => d.Player)
            .WithMany()
            .HasForeignKey(d => d.PlayerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Round>()
            .HasOne(r => r.Player)
            .WithMany()
            .HasForeignKey(r => r.PlayerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Round>()
            .HasOne(r => r.Course)
            .WithMany()
            .HasForeignKey(r => r.CourseId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Score>()
            .HasIndex(s => new { s.RoundId, s.HoleId })
            .IsUnique();

        modelBuilder.Entity<Score>()
            .HasOne(s => s.Round)
            .WithMany(r => r.Scores)
            .HasForeignKey(s => s.RoundId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Score>()
            .HasOne(s => s.Hole)
            .WithMany()
            .HasForeignKey(s => s.HoleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}