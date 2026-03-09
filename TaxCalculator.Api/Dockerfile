# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["TaxCalculator.Api/TaxCalculator.Api.csproj", "TaxCalculator.Api/"]
COPY ["TaxCalculator.Application/TaxCalculator.Application.csproj", "TaxCalculator.Application/"]
COPY ["TaxCalculator.Domain/TaxCalculator.Domain.csproj", "TaxCalculator.Domain/"]
COPY ["TaxCalculator.Infrastructure/TaxCalculator.Infrastructure.csproj", "TaxCalculator.Infrastructure/"]
RUN dotnet restore "./TaxCalculator.Api/TaxCalculator.Api.csproj"
COPY . .
WORKDIR "/src/TaxCalculator.Api"
RUN dotnet build "./TaxCalculator.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Running tests
FROM build AS test
WORKDIR "/src/TaxCalculator.Tests"
RUN dotnet test "TaxCalculator.Tests.csproj" --configuration Release --logger:trx

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./TaxCalculator.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TaxCalculator.Api.dll"]