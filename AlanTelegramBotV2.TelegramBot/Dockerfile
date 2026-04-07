#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["AlanTelegramBotV2.TelegramBot/AlanTelegramBotV2.TelegramBot.csproj", "AlanTelegramBotV2.TelegramBot/"]
RUN dotnet restore "./AlanTelegramBotV2.TelegramBot/./AlanTelegramBotV2.TelegramBot.csproj"
COPY . .
WORKDIR "/src/AlanTelegramBotV2.TelegramBot"
RUN dotnet build "./AlanTelegramBotV2.TelegramBot.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./AlanTelegramBotV2.TelegramBot.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AlanTelegramBotV2.TelegramBot.dll"]