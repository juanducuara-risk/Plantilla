# ── Etapa 1: Build ────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiar archivos de proyecto para restaurar dependencias (mejor caché)
COPY ["src/RiskConsulting.API/RiskConsulting.API.csproj",           "src/RiskConsulting.API/"]
COPY ["src/RiskConsulting.Application/RiskConsulting.Application.csproj", "src/RiskConsulting.Application/"]
COPY ["src/RiskConsulting.Infrastructure/RiskConsulting.Infrastructure.csproj", "src/RiskConsulting.Infrastructure/"]
COPY ["src/RiskConsulting.Domain/RiskConsulting.Domain.csproj",     "src/RiskConsulting.Domain/"]

RUN dotnet restore "src/RiskConsulting.API/RiskConsulting.API.csproj"

# Copiar todo el código fuente
COPY . .

# Publicar en modo Release
RUN dotnet publish "src/RiskConsulting.API/RiskConsulting.API.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore

# ── Etapa 2: Runtime ──────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Carpeta para logs y storage de adjuntos
RUN mkdir -p /app/logs /app/storage

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "RiskConsulting.API.dll"]
