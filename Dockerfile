# Multi-stage Dockerfile for .NET 10 Web API on Render
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files and restore dependencies
COPY ["AddisMedConnect.Api/AddisMedConnect.Api.csproj", "AddisMedConnect.Api/"]
COPY ["AddisMedConnect.Application/AddisMedConnect.Application.csproj", "AddisMedConnect.Application/"]
COPY ["AddisMedConnect.Domain/AddisMedConnect.Domain.csproj", "AddisMedConnect.Domain/"]
COPY ["AddisMedConnect.Infrastructure/AddisMedConnect.Infrastructure.csproj", "AddisMedConnect.Infrastructure/"]

RUN dotnet restore "AddisMedConnect.Api/AddisMedConnect.Api.csproj"

# Copy full source and publish
COPY . .
WORKDIR "/src/AddisMedConnect.Api"
RUN dotnet publish "AddisMedConnect.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime Image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Render exposes and injects the PORT environment variable
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "AddisMedConnect.Api.dll"]
