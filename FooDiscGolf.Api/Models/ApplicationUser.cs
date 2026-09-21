using Microsoft.AspNetCore.Identity;

namespace FooDiscGolf.Api.Models;

public class ApplicationUser : IdentityUser
{
    public Player? Player { get; set; }

    public UserApiToken? ApiToken { get; set; }
}
