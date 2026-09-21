using FooDiscGolf.Api.DTOs;
using FooDiscGolf.Api.Models;
using FooDiscGolf.Api.Services;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace FooDiscGolf.Api.Data;

public class DevelopmentDataSeeder
{
    private readonly AppDbContext _context;
    private readonly IDiscItService _discItService;
    private readonly ICourseApiService _courseApiService;
    private readonly ILogger<DevelopmentDataSeeder> _logger;

    public DevelopmentDataSeeder(
        AppDbContext context,
        IDiscItService discItService,
        ICourseApiService courseApiService,
        ILogger<DevelopmentDataSeeder> logger)
    {
        _context = context;
        _discItService = discItService;
        _courseApiService = courseApiService;
        _logger = logger;
    }

    public async Task SeedAsync(int playerCount)
    {
        await SeedPlayersAsync(playerCount);
        await SeedCoursesAsync();
        await SeedHolesAsync();
        await SeedDiscCatalogAsync();
        await SeedDiscsAsync();
    }

    private async Task SeedPlayersAsync(int playerCount)
    {
        if (await _context.Players.AnyAsync())
        {
            return;
        }

        var firstNames = new[]
        {
            "Vinnie",
            "Greg",
            "Paul",
            "Chris",
            "Daniel",
            "David",
            "Eric",
            "Jason",
            "Jeff",
            "John",
            "Kevin",
            "Mark",
            "Matt",
            "Mike",
            "Nick",
            "Ryan",
            "Sarah",
            "Stephanie",
            "Tom",
            "Tyler"
        };

        var lastNames = new[]
        {
            "Anderson",
            "Baker",
            "Brown",
            "Campbell",
            "Carter",
            "Davis",
            "Edwards",
            "Fisher",
            "Garcia",
            "Harris",
            "Johnson",
            "King",
            "Martin",
            "Miller",
            "Parker",
            "Robinson",
            "Smith",
            "Taylor",
            "Thompson",
            "Williams"
        };

        var random = new Random();

        var players = new List<Player>();

        for (var i = 0; i < playerCount; i++)
        {
            var firstName =
                firstNames[random.Next(firstNames.Length)];

            var lastName =
                lastNames[random.Next(lastNames.Length)];

            players.Add(new Player
            {
                FirstName = firstName,
                LastName = lastName,
                Email =
                    $"{firstName.ToLower()}.{lastName.ToLower()}{i + 1}@example.com",
                Rating = random.Next(600, 1051),
                CreatedDate =
                    DateTime.UtcNow.AddDays(-random.Next(1, 365))
            });
        }

        await _context.Players.AddRangeAsync(players);
        await _context.SaveChangesAsync();
    }

    private async Task SeedCoursesAsync()
    {
        if (await _context.Courses.AnyAsync())
        {
            return;
        }

        CourseApiResponse response;

        try
        {
            response =
                await _courseApiService.GetCoursesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Unable to seed courses because the external DiscGolfAPI service is unavailable. Continuing startup.");

            return;
        }

        if (response.Courses.Count == 0)
        {
            return;
        }

        var uniqueCourses = response.Courses
            .Where(c => !string.IsNullOrWhiteSpace(c.Id))
            .GroupBy(
                c => c.Id,
                StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First())
            .ToList();

        var courses = uniqueCourses
            .Select(apiCourse => new Course
            {
                ExternalId = apiCourse.Id,
                Name = apiCourse.Name,
                Location = apiCourse.Locality ?? "Unknown",
                Description =
                    "Course data supplied by DiscGolfAPI.",
                NumberOfHoles = apiCourse.Holes ?? 18,
                Latitude = apiCourse.Lat,
                Longitude = apiCourse.Lon,
                Website = apiCourse.Website,
                CreatedDate = DateTime.UtcNow
            })
            .ToList();

        if (courses.Count == 0)
        {
            return;
        }

        await _context.Courses.AddRangeAsync(courses);
        await _context.SaveChangesAsync();
    }

    private async Task SeedDiscCatalogAsync()
    {
        if (await _context.DiscCatalog.AnyAsync())
        {
            return;
        }

        IReadOnlyList<DiscItDisc> discItDiscs;

        try
        {
            discItDiscs =
                await _discItService.GetAllAsync();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Unable to seed the disc catalog because the DiscIt service is unavailable. Creating development catalog entries instead.");

            await SeedDevelopmentDiscCatalogAsync();
            return;
        }

        if (discItDiscs.Count == 0)
        {
            _logger.LogWarning(
                "The DiscIt service returned no discs. Creating development catalog entries instead.");

            await SeedDevelopmentDiscCatalogAsync();
            return;
        }

        var discs = new List<DiscCatalog>();

        foreach (var discItDisc in discItDiscs
            .GroupBy(d => new
            {
                Manufacturer = d.Brand.Trim(),
                Name = d.Name.Trim()
            })
            .Select(g => g.First()))
        {
            if (!decimal.TryParse(
                    discItDisc.Speed,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out var speed))
            {
                continue;
            }

            if (!decimal.TryParse(
                    discItDisc.Glide,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out var glide))
            {
                continue;
            }

            if (!decimal.TryParse(
                    discItDisc.Turn,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out var turn))
            {
                continue;
            }

            if (!decimal.TryParse(
                    discItDisc.Fade,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out var fade))
            {
                continue;
            }

            discs.Add(new DiscCatalog
            {
                Manufacturer = discItDisc.Brand.Trim(),
                Name = discItDisc.Name.Trim(),
                Category = discItDisc.Category,
                Speed = speed,
                Glide = glide,
                Turn = turn,
                Fade = fade,
                Stability = discItDisc.Stability,
                Link = discItDisc.Link,
                Pic = discItDisc.Pic
            });
        }

        if (discs.Count == 0)
        {
            _logger.LogWarning(
                "The DiscIt service returned discs, but none could be converted into catalog entries. Creating development catalog entries instead.");

            await SeedDevelopmentDiscCatalogAsync();
            return;
        }

        await _context.DiscCatalog.AddRangeAsync(discs);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Seeded {Count} disc catalog entries from DiscIt.",
            discs.Count);
    }

    private async Task SeedDevelopmentDiscCatalogAsync()
    {
        var developmentDiscs = new List<DiscCatalog>
        {
            new()
            {
                Manufacturer = "Innova",
                Name = "Aviar",
                Category = "Putter",
                Speed = 2,
                Glide = 3,
                Turn = 0,
                Fade = 1
            },
            new()
            {
                Manufacturer = "Discraft",
                Name = "Buzzz",
                Category = "Midrange",
                Speed = 5,
                Glide = 4,
                Turn = -1,
                Fade = 1
            },
            new()
            {
                Manufacturer = "Innova",
                Name = "Destroyer",
                Category = "Distance Driver",
                Speed = 12,
                Glide = 5,
                Turn = -1,
                Fade = 3
            }
        };

        await _context.DiscCatalog.AddRangeAsync(
            developmentDiscs);

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Seeded {Count} development disc catalog entries.",
            developmentDiscs.Count);
    }

    private async Task SeedDiscsAsync()
    {
        if (await _context.Discs.AnyAsync())
        {
            return;
        }

        var players = await _context.Players
            .OrderBy(p => p.Id)
            .ToListAsync();

        if (players.Count == 0)
        {
            return;
        }

        var catalogDiscs = await _context.DiscCatalog
            .Where(d =>
                d.Name == "Destroyer" ||
                d.Name == "Buzzz" ||
                d.Name == "Aviar")
            .ToListAsync();

        if (catalogDiscs.Count == 0)
        {
            _logger.LogWarning(
                "No development discs were found in the catalog. No player discs will be seeded.");

            return;
        }

        var discs = new List<Disc>();

        foreach (var player in players)
        {
            foreach (var catalogDisc in catalogDiscs)
            {
                discs.Add(new Disc
                {
                    PlayerId = player.Id,
                    DiscCatalogId = catalogDisc.Id
                });
            }
        }

        await _context.Discs.AddRangeAsync(discs);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Seeded {Count} player discs for {PlayerCount} players.",
            discs.Count,
            players.Count);
    }
    private async Task SeedHolesAsync()
    {
        if (await _context.Holes.AnyAsync())
        {
            return;
        }

        var courses = await _context.Courses
            .OrderBy(c => c.Id)
            .ToListAsync();

        if (courses.Count == 0)
        {
            return;
        }

        var holes = new List<Hole>();

        foreach (var course in courses)
        {
            // Use the course ID as the seed so the generated
            // hole data stays the same every time we reseed.
            var random = new Random(course.Id);

            for (var holeNumber = 1;
                 holeNumber <= course.NumberOfHoles;
                 holeNumber++)
            {
                var par = GenerateHolePar(random);
                var distance = GenerateHoleDistance(random, par);

                holes.Add(new Hole
                {
                    CourseId = course.Id,
                    HoleNumber = holeNumber,
                    Par = par,
                    Distance = distance
                });
            }
        }

        await _context.Holes.AddRangeAsync(holes);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Seeded {HoleCount} holes for {CourseCount} courses.",
            holes.Count,
            courses.Count);
    }
    private static int GenerateHolePar(Random random)
    {
        var roll = random.Next(100);

        return roll switch
        {
            < 65 => 3,
            < 95 => 4,
            _ => 5
        };
    }

    private static int GenerateHoleDistance(Random random, int par)
    {
        return par switch
        {
            3 => random.Next(180, 351),
            4 => random.Next(350, 601),
            5 => random.Next(550, 901),
            _ => random.Next(200, 501)
        };
    }
}
