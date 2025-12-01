# -----------------------
# Build Stage
# -----------------------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy solution and ApiGateway project file
COPY src/ApiGateway/*.csproj ./ApiGateway/
COPY TenantPay.sln ./

# Restore dependencies
RUN dotnet restore ./ApiGateway/ApiGateway.csproj

# Copy all source code
COPY src/ApiGateway/ ./ApiGateway/

# Build and publish
RUN dotnet publish ./ApiGateway/ApiGateway.csproj -c Release -o /app/out

# -----------------------
# Runtime Stage
# -----------------------
FROM mcr.microsoft.com/dotnet/aspnet:8.0
# Add non-root user

WORKDIR /app

# Install curl for healthcheck
RUN apt-get update && apt-get install -y curl

RUN useradd -m appuser
USER appuser

# Copy published files
COPY --from=build /app/out .

# Expose port
EXPOSE 80

# Healthcheck
HEALTHCHECK --interval=30s --timeout=5s --start-period=5s --retries=3 \
  CMD curl -f http://localhost/health || exit 1

# Run the service
ENTRYPOINT ["dotnet", "ApiGateway.dll"]
