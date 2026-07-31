# Recipe & Weather Hub

An ASP.NET Core MVC (.NET 10) dashboard that combines MealDB recipe discovery with OpenWeather forecasts.

## Features

- AJAX recipe and city weather searches
- Meal details, ingredients, instructions, tags, and video links
- PostgreSQL-backed recipe favorites
- Responsive Bootstrap UI, dark mode, loading states, and validation
- API client caching, response compression, async service layer, and repository abstraction
- Health check endpoint (`/health`), rate limiting, and forwarded-headers support for reverse-proxy deployments

## Run locally

1. Install the .NET 10 SDK and PostgreSQL (or run one via Docker: `docker run -e POSTGRES_PASSWORD=postgres -p 5432:5432 postgres:17-alpine`).
2. Add a valid OpenWeather key with `dotnet user-secrets set "WeatherApiKey" "your-key" --project RecipeWeatherHub.Web`.
3. Restore and create the database:
   `dotnet restore --configfile NuGet.Config`
   `dotnet ef database update --project RecipeWeatherHub.Web`
4. Run: `dotnet run --project RecipeWeatherHub.Web`.

MealDB does not require an API key. The project does not include secrets; `appsettings.json` contains a safe placeholder only.

## Tests

`dotnet test` runs the unit test suite (`RecipeWeatherHub.Web.Tests`).

## Run with Docker Compose

1. Copy `.env.example` to `.env` and set `WEATHER_API_KEY` and a strong `POSTGRES_PASSWORD`.
2. `docker compose up --build`.

The `web` service applies EF Core migrations automatically on startup (`ApplyMigrationsOnStartup=true`) and serves the app on `http://localhost:8080`. PostgreSQL runs in the `db` service with a persisted volume.

## Deployment

- `Dockerfile` is a multi-stage build that publishes a Release build onto the `aspnet:10.0-noble-chiseled` runtime image (minimal attack surface, non-root user).
- `.github/workflows/ci.yml` restores, builds, and runs tests on every push/PR, and builds+pushes a container image to GHCR (`ghcr.io/<repo>`) on pushes to `main`.
- Configure the following at deploy time via environment variables (never commit real secrets):
  - `ConnectionStrings__DefaultConnection` — production database connection string (or `DATABASE_URL` as a `postgres://user:pass@host:port/db` URL, which is parsed automatically — this is the format Render and similar hosts inject).
  - `WeatherApiKey` — OpenWeather API key.
  - `ApplyMigrationsOnStartup` — set to `true` to run pending EF Core migrations on boot (recommended for single-instance deployments; run migrations as a separate release step for multi-instance rollouts).
  - `PORT` — if set, the app binds to it instead of the default (used by Render and similar platforms that assign the listen port dynamically).
- The app expects to run behind a reverse proxy/load balancer that sets `X-Forwarded-For`/`X-Forwarded-Proto`; `UseForwardedHeaders` is already configured.
- `/health` reports database connectivity for liveness/readiness probes.

### Deploy to Render (free tier)

`render.yaml` is a Render Blueprint that provisions the web service (built from this repo's `Dockerfile`) and a free PostgreSQL database, and wires `DATABASE_URL` and `ApplyMigrationsOnStartup` automatically.

1. Push this repo to GitHub (already done if you're reading this from the repo).
2. In the Render dashboard: **New > Blueprint**, connect the GitHub repo, and select this branch.
3. Render will prompt for the one secret not defined in the blueprint: `WeatherApiKey`. Paste your OpenWeather API key.
4. Click **Apply**. Render builds the Docker image, provisions the free Postgres instance, and deploys. The free web service tier spins down after 15 minutes of inactivity and cold-starts (~30-60s) on the next request.

Note: Render's free PostgreSQL databases expire 90 days after creation (Render will email a warning beforehand). For a longer-lived free database, look at Neon or Supabase and set `DATABASE_URL` to their connection string instead of using the bundled `recipeweatherhub-db`.
