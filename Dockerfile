# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

# Restore in its own layer, so source changes do not download packages again.
COPY global.json Directory.Build.props Directory.Packages.props .editorconfig ./
COPY --parents src/**/*.csproj src/**/packages.lock.json ./
RUN dotnet restore src/Api/Api.csproj --locked-mode

COPY src/ src/
RUN dotnet publish src/Api/Api.csproj --configuration Release --no-restore --output /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "MealPlanner.Api.dll"]
