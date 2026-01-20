# Central API Dockerfile
# Retail Management System - Headquarters Application

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy NuGet configuration (for private feeds)
COPY ["nuget.config", "./"]

# Copy project files for restore
COPY ["RetailManagementSystem.Central.Api/RetailManagementSystem.Central.Api.csproj", "RetailManagementSystem.Central.Api/"]
COPY ["RetailManagementSystem.Api.Contracts/RetailManagementSystem.Api.Contracts.csproj", "RetailManagementSystem.Api.Contracts/"]
COPY ["RetailManagementSystem.Application/RetailManagementSystem.Application.csproj", "RetailManagementSystem.Application/"]
COPY ["RetailManagementSystem.Domain/RetailManagementSystem.Domain.csproj", "RetailManagementSystem.Domain/"]
COPY ["RetailManagementSystem.Infrastructure/RetailManagementSystem.Infrastructure.csproj", "RetailManagementSystem.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "RetailManagementSystem.Central.Api/RetailManagementSystem.Central.Api.csproj"

# Copy all source files
COPY . .

# Build the application
WORKDIR "/src/RetailManagementSystem.Central.Api"
RUN dotnet build "RetailManagementSystem.Central.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "RetailManagementSystem.Central.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=5s --retries=3 \
    CMD curl -f http://localhost:8080/swagger/index.html || exit 1

ENTRYPOINT ["dotnet", "RetailManagementSystem.Central.Api.dll"]
