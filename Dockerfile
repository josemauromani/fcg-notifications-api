FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restaura primeiro só os .csproj para aproveitar o cache de camadas
COPY src/FCG.Contracts/FCG.Contracts.csproj src/FCG.Contracts/
COPY src/FCG.Notifications.Application/FCG.Notifications.Application.csproj src/FCG.Notifications.Application/
COPY src/FCG.Notifications.Api/FCG.Notifications.Api.csproj src/FCG.Notifications.Api/
RUN dotnet restore src/FCG.Notifications.Api/FCG.Notifications.Api.csproj

COPY src/ src/
RUN dotnet publish src/FCG.Notifications.Api/FCG.Notifications.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "FCG.Notifications.Api.dll"]
