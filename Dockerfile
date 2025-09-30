# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Create non-root user for security
RUN adduser --disabled-password --gecos '' appuser

# Copy and restore dependencies first (better layer caching)
COPY ["src/CentralKitchen/CentralKitchen.sln", "."]
COPY ["src/CentralKitchen/CentralKitchen.API.csproj", "src/CentralKitchen/"]
COPY ["src/CentralKitchen.Client/CentralKitchen.Client.csproj", "src/CentralKitchen.Client/"]
COPY ["src/CentralKitchen.Shared/CentralKitchen.Shared.csproj", "src/CentralKitchen.Shared/"]

# Restore packages with optimizations
RUN dotnet restore "src/CentralKitchen/CentralKitchen.API.csproj" \
    --runtime linux-x64 \
    --verbosity minimal \
    --disable-parallel

# Copy source code
COPY . .

# Build and publish with optimizations
RUN dotnet publish "src/CentralKitchen/CentralKitchen.API.csproj" \
    -c Release \
    -o /app/publish \
    --runtime linux-x64 \
    -p:TreatWarningsAsErrors=false \
    -p:Nullable=disable

# Runtime stage - use distroless for smaller, more secure image
FROM mcr.microsoft.com/dotnet/aspnet:8.0-jammy AS runtime
WORKDIR /app

# Create non-root user
RUN groupadd -r appuser && useradd -r -g appuser appuser

# Install security updates, curl for health checks, and clean up
RUN apt-get update && \
    apt-get upgrade -y && \
    apt-get install -y --no-install-recommends curl && \
    apt-get clean && \
    rm -rf /var/lib/apt/lists/* && \
    rm -rf /tmp/* && \
    rm -rf /var/tmp/*

# Copy published app
COPY --from=build /app/publish .

# Set ownership to non-root user
RUN chown -R appuser:appuser /app
USER appuser

# Expose port
EXPOSE 8080

# Environment variables
ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_URLS=http://+:8080 \
    DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1 \
    DOTNET_RUNNING_IN_CONTAINER=true

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD curl -f http://localhost:8080/api/health || exit 1

# Use exec form for better signal handling
ENTRYPOINT ["dotnet", "CentralKitchen.API.dll"]
