# FooDiscGolf

A disc golf tracker: players, courses, rounds and scorecards, each player's
bag of discs, and a browsable disc catalog.

## Solution layout

| Project | What it is |
| --- | --- |
| `FooDiscGolf.Api` | ASP.NET Core 8 Web API. EF Core + SQL Server, ASP.NET Core Identity bearer-token endpoints, Swagger UI in Development. |
| `FooDiscGolf.Web` | Blazor Web App (interactive server) front end. Cookie sign-in, talks to the API over HTTP. |

External data sources used by the API:

- [DiscIt API](https://discit-api.fly.dev/) - disc flight numbers for the catalog
- [Disc Golf API](https://io.discgolfapi.com/) - course data

## Prerequisites

- .NET 8 SDK
- SQL Server LocalDB (installed with Visual Studio's data workload)
- Visual Studio with `.slnx` support, or a .NET SDK recent enough to build `.slnx` files from the CLI

## Running locally

1. Open `FooDiscGolf.slnx` and start **both** `FooDiscGolf.Api` and `FooDiscGolf.Web`
   (multiple startup projects).
2. API: <https://localhost:5001> (Swagger at `/swagger`).
   Web: <https://localhost:5050>.
3. In the Development environment the API applies EF Core migrations on
   startup and seeds sample players, courses and disc catalog data.
4. No email provider is configured. Account-confirmation links are written to
   the API's log output by `DevelopmentEmailSender`. Sign-up currently goes
   through the Development-only `/register-development` endpoint, which reads
   `WebApp:BaseUrl` from `FooDiscGolf.Api/appsettings.Development.json`.

The default connection string points at `(localdb)\MSSQLLocalDB`, database
`FooDiscGolf`. Override it in `appsettings.Development.json` or user secrets rather
than editing `appsettings.json`.

## Migrations

```powershell
dotnet ef migrations add <Name> --project FooDiscGolf.Api
dotnet ef database update --project FooDiscGolf.Api
```
