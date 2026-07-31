# Recipe & Weather Hub

An ASP.NET Core MVC (.NET 10) dashboard that combines MealDB recipe discovery with OpenWeather forecasts.

## Features

- AJAX recipe and city weather searches
- Meal details, ingredients, instructions, tags, and video links
- SQL Server-backed recipe favorites
- Responsive Bootstrap UI, dark mode, loading states, and validation
- API client caching, response compression, async service layer, and repository abstraction
- Health check endpoint (`/health`), rate limiting, and forwarded-headers support for reverse-proxy deployments

## Run locally

1. Install the .NET 10 SDK and SQL Server (LocalDB on Windows, or a container elsewhere).
2. Add a valid OpenWeather key with `dotnet user-secrets set "WeatherApiKey" "your-key" --project RecipeWeatherHub.Web`.
3. Restore and create the database:
   `dotnet restore --configfile NuGet.Config`
   `dotnet ef database update --project RecipeWeatherHub.Web`
4. Run: `dotnet run --project RecipeWeatherHub.Web`.

MealDB does not require an API key. The project does not include secrets; `appsettings.json` contains a safe placeholder only.

## Tests

`dotnet test` runs the unit test suite (`RecipeWeatherHub.Web.Tests`).

## Run with Docker Compose

1. Copy `.env.example` to `.env` and set `WEATHER_API_KEY` and a strong `SQL_SA_PASSWORD`.
2. `docker compose up --build`.

The `web` service applies EF Core migrations automatically on startup (`ApplyMigrationsOnStartup=true`) and serves the app on `http://localhost:8080`. SQL Server runs in the `db` service with a persisted volume.

## Deployment

- `Dockerfile` is a multi-stage build that publishes a Release build onto the `aspnet:10.0-noble-chiseled` runtime image (minimal attack surface, non-root user).
- `.github/workflows/ci.yml` restores, builds, and runs tests on every push/PR, and builds+pushes a container image to GHCR (`ghcr.io/<repo>`) on pushes to `main`.
- Configure the following at deploy time via environment variables (never commit real secrets):
  - `ConnectionStrings__DefaultConnection` — production database connection string.
  - `WeatherApiKey` — OpenWeather API key.
  - `ApplyMigrationsOnStartup` — set to `true` to run pending EF Core migrations on boot (recommended for single-instance deployments; run migrations as a separate release step for multi-instance rollouts).
- The app expects to run behind a reverse proxy/load balancer that sets `X-Forwarded-For`/`X-Forwarded-Proto`; `UseForwardedHeaders` is already configured.
- `/health` reports database connectivity for liveness/readiness probes.
