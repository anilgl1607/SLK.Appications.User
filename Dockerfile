# ==============================================================================
# Stage 1: Runtime Base Image
# ==============================================================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Run as non-root user (app user is built into .NET container images)
USER $APP_UID

# ==============================================================================
# Stage 2: Build & Publish
# ==============================================================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG GITHUB_TOKEN
ARG BUILD_CONFIGURATION=Release

WORKDIR /src

# Copy all project files to leverage Docker layer caching on restore
COPY ["src/Hosts/SLK.User.Api/SLK.User.Api.csproj", "src/Hosts/SLK.User.Api/"]
COPY ["src/Data/SLK.DataAccess/SLK.DataAccess.csproj", "src/Data/SLK.DataAccess/"]
COPY ["src/Data/SLK.EfCore/SLK.EfCore.csproj", "src/Data/SLK.EfCore/"]
COPY ["src/Services/SLK.BServices/SLK.BServices.csproj", "src/Services/SLK.BServices/"]
COPY ["src/Services/SLK.Dto/SLK.Dto.csproj", "src/Services/SLK.Dto/"]
COPY ["src/Models/SLK.Models/SLK.Models.csproj", "src/Models/SLK.Models/"]

# Configure GitHub Packages source if GITHUB_TOKEN is supplied
RUN if [ -n "$PACKAGE_TOKEN" ]; then \
         dotnet nuget add source "https://nuget.pkg.github.com/anilgl1607/index.json" \
            --name "github" \
            --username "${{ github.actor }}" \
            --password ${{ secrets.PACKAGE_TOKEN }} \
            --store-password-in-clear-text; \

# Restore dependencies
RUN dotnet restore "src/Hosts/SLK.User.Api/SLK.User.Api.csproj"

# Copy remaining source code
COPY src/ src/

# Build and publish release binaries
WORKDIR "/src/src/Hosts/SLK.User.Api"
RUN dotnet publish "SLK.User.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# ==============================================================================
# Stage 3: Final Production Image
# ==============================================================================
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "SLK.User.Api.dll"]

