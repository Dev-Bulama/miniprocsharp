# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY global.json NuGet.Config RecipeWeatherHub.slnx ./
COPY RecipeWeatherHub.Web/RecipeWeatherHub.Web.csproj RecipeWeatherHub.Web/
RUN dotnet restore --configfile NuGet.Config RecipeWeatherHub.Web/RecipeWeatherHub.Web.csproj

COPY RecipeWeatherHub.Web/ RecipeWeatherHub.Web/
RUN dotnet publish RecipeWeatherHub.Web/RecipeWeatherHub.Web.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled AS runtime
WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_URLS=http://+:8080 \
    DOTNET_RUNNING_IN_CONTAINER=true

COPY --from=build /app/publish .

USER $APP_UID
EXPOSE 8080

ENTRYPOINT ["dotnet", "RecipeWeatherHub.Web.dll"]
