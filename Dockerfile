# Etapa 1: Compilación y publicación en .NET 9 SDK
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiar archivos de proyecto para aprovechar caché de restauración
COPY ["src/Logistics.Domain/Logistics.Domain.csproj", "src/Logistics.Domain/"]
COPY ["src/Logistics.Application/Logistics.Application.csproj", "src/Logistics.Application/"]
COPY ["src/Logistics.Infrastructure/Logistics.Infrastructure.csproj", "src/Logistics.Infrastructure/"]
COPY ["src/Logistics.Api/Logistics.Api.csproj", "src/Logistics.Api/"]
RUN dotnet restore "src/Logistics.Api/Logistics.Api.csproj"

# Copiar código fuente y publicar en Release
COPY src/ src/
RUN dotnet publish "src/Logistics.Api/Logistics.Api.csproj" -c Release -o /app/publish --no-restore

# Etapa 2: Runtime liviano ASP.NET Core 9
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Logistics.Api.dll"]
