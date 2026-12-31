# Production image, following Microsoft's two-stage Dockerfile:
# https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/docker/building-net-docker-images?view=aspnetcore-10.0
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

# Restore as its own layer, so it's cached until the .csproj changes
COPY WebApplication1.csproj .
RUN dotnet restore WebApplication1.csproj

COPY . .
RUN dotnet publish WebApplication1.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
# curl for the compose health check: the .NET images don't include it
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /app .
# The image's non-root user; the app listens on 8080 (the .NET 8+ image default)
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "WebApplication1.dll"]
