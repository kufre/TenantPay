# -----------------------
# Build stage
# -----------------------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy solution and project files
COPY TenantPay.sln ./
COPY src/Services/CustomerService/*.csproj ./src/Services/CustomerService/
COPY src/Shared/*.csproj ./src/Shared/

# Restore dependencies
RUN dotnet restore ./src/Services/CustomerService/CustomerService.csproj

# Copy all source code
COPY src/Services/CustomerService/ ./src/Services/CustomerService/
COPY src/Shared/ ./src/Shared/

# Build and publish
RUN dotnet publish ./src/Services/CustomerService/CustomerService.csproj -c Release -o /app/out

# -----------------------
# Runtime stage
# -----------------------
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Install curl for healthcheck
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Add non-root user
RUN useradd -m appuser
# Copy published files before switching user
COPY --from=build /app/out . 
USER appuser

# Expose port
EXPOSE 80

# Healthcheck
HEALTHCHECK --interval=30s --timeout=5s --start-period=5s --retries=3 \
  CMD curl -f http://localhost/api/v1/Customer/Health || exit 1

# Run the service
ENTRYPOINT ["dotnet", "CustomerService.dll"]
