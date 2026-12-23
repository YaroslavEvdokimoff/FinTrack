# Этап 1: Базовый образ среды выполнения .NET 10.0 (Linux)
FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
WORKDIR /app

# Этап 2: Сборка проекта из исходного кода
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["FinTrack/FinTrack.csproj", "FinTrack/"]
RUN dotnet restore "./FinTrack/FinTrack.csproj"
COPY . .
WORKDIR "/src/FinTrack"
RUN dotnet build "./FinTrack.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Этап 3: Публикация релизных артефактов
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./FinTrack.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Этап 4: Финальный легковесный образ для запуска
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FinTrack.dll"]
