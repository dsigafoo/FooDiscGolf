namespace FooDiscGolf.Web.SiteMap;

/// <summary>
/// Single source of truth for every page URL in the app.
/// Pages, layouts and the menu should link through these members
/// instead of hard-coding strings.
///
/// NOTE: Razor does not allow constants in @page directives, so the
/// @page "..." literal at the top of each page must be kept in sync
/// with the matching value below.
/// </summary>
public static class AppRoutes
{
    public const string Home = "/";
    public const string Login = "/login";
    public const string Register = "/register";
    public const string ConfirmEmail = "/confirm-email";

    public const string Players = "/players";
    public const string CreatePlayer = "/players/create";

    public const string Courses = "/courses";

    public const string Rounds = "/rounds";
    public const string CurrentRounds = "/rounds/current";

    public const string Discs = "/discs";
    public const string DiscCatalog = "/disc-catalog";

    public static string Player(int playerId) =>
        $"{Players}/{playerId}";

    public static string Round(int roundId) =>
        $"{Rounds}/{roundId}";

    public static string RoundsForPlayer(int playerId) =>
        $"{Rounds}?playerId={playerId}";
}
