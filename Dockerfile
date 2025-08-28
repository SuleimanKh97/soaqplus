# Use the official .NET 8 runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Use the .NET 8 SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy project file and restore dependencies
COPY ["LivestockMarketplace.Api/LivestockMarketplace.Api.csproj", "LivestockMarketplace.Api/"]
RUN dotnet restore "LivestockMarketplace.Api/LivestockMarketplace.Api.csproj"

# Copy all source files
COPY . .
WORKDIR "/src/LivestockMarketplace.Api"

# Build the application
RUN dotnet build "LivestockMarketplace.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish the application
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "LivestockMarketplace.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Final stage
FROM base AS final
WORKDIR /app

# Create directories for uploads and logs
RUN mkdir -p /app/wwwroot/uploads
RUN mkdir -p /app/logs

# Copy published application
COPY --from=publish /app/publish .

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Create a non-root user for security
RUN addgroup --group appgroup && adduser --ingroup appgroup --disabled-password appuser
RUN chown -R appuser:appgroup /app
USER appuser

ENTRYPOINT ["dotnet", "LivestockMarketplace.Api.dll"]