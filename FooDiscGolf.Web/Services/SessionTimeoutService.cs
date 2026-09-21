using Microsoft.AspNetCore.Components;

namespace FooDiscGolf.Web.Services;

public class SessionTimeoutService
{
    private readonly NavigationManager _navigationManager;

    public SessionTimeoutService(
        NavigationManager navigationManager)
    {
        _navigationManager = navigationManager;
    }

    public void RedirectToLogin()
    {
        _navigationManager.NavigateTo(
            "/login?timeout=1",
            forceLoad: true);
    }
}


