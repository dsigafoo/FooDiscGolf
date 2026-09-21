namespace FooDiscGolf.Web.SiteMap;

/// <summary>
/// One entry in the application menu.
/// </summary>
/// <param name="Title">Text shown in the sidebar and on the dashboard card.</param>
/// <param name="Href">Target URL (use <see cref="AppRoutes"/>).</param>
/// <param name="Icon">Emoji shown next to the title.</param>
/// <param name="Description">Short blurb used on the dashboard card.</param>
/// <param name="ExactMatch">
/// True when the sidebar link should only be highlighted on an exact URL
/// match (needed for the "/" dashboard entry).
/// </param>
/// <param name="ShowOnDashboard">True to also render a card on the dashboard.</param>
public sealed record MenuItem(
    string Title,
    string Href,
    string Icon,
    string Description,
    bool ExactMatch = false,
    bool ShowOnDashboard = true);

/// <summary>
/// The one place the application menu is defined. The sidebar
/// (NavMenu.razor) and the dashboard (Home.razor) both render from
/// these lists, so adding a page to the menu is a one-line change here.
/// </summary>
public static class AppMenu
{
    /// <summary>Items shown to signed-in users.</summary>
    public static IReadOnlyList<MenuItem> Main { get; } = new[]
    {
        new MenuItem(
            "Dashboard", AppRoutes.Home, "🏠",
            "Overview of your FooDiscGolf data.",
            ExactMatch: true, ShowOnDashboard: false),

        new MenuItem(
            "Players", AppRoutes.Players, "👥",
            "View and manage disc golf players."),

        new MenuItem(
            "Courses", AppRoutes.Courses, "📍",
            "View and manage disc golf courses."),

        new MenuItem(
            "Rounds", AppRoutes.Rounds, "🥏",
            "Track rounds and scores."),

        new MenuItem(
            "My Discs", AppRoutes.Discs, "🎒",
            "Manage the discs in a player's bag."),

        new MenuItem(
            "Disc Catalog", AppRoutes.DiscCatalog, "💿",
            "Browse the available discs.")
    };

    /// <summary>Items shown to visitors who are not signed in.</summary>
    public static IReadOnlyList<MenuItem> Anonymous { get; } = new[]
    {
        new MenuItem(
            "Login", AppRoutes.Login, "🔑",
            "Sign in to your FooDiscGolf account.",
            ShowOnDashboard: false)
    };
}
