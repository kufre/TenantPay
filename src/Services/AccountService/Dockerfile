# -----------------------
# Build stage
# -----------------------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy solution and project files
COPY TenantPay.sln ./
COPY src/Services/AccountService/*.csproj ./src/Services/AccountService/
COPY src/Shared/*.csproj ./src/Shared/

# Restore dependencies
RUN dotnet restore ./src/Services/AccountService/AccountService.csproj

# Copy all source code
COPY src/Services/AccountService/ ./src/Services/AccountService/
COPY src/Shared/ ./src/Shared/

# Build and publish
RUN dotnet publish ./src/Services/AccountService/AccountService.csproj -c Release -o /app/out

# -----------------------
# Runtime stage
# -----------------------
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Add non-root user
RUN useradd -m appuser
USER appuser

# Copy published files
COPY --from=build /app/out .

# Expose port
EXPOSE 80

# Healthcheck
HEALTHCHECK --interval=30s --timeout=5s --start-period=5s --retries=3 \
  CMD curl -f http://localhost/api/v1/Account/health || exit 1

# Run the service
ENTRYPOINT ["dotnet", "AccountService.dll"]