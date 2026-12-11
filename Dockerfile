# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY src/AuctionSystem.Api/AuctionSystem.Api.csproj src/AuctionSystem.Api/
RUN dotnet restore src/AuctionSystem.Api/AuctionSystem.Api.csproj

COPY src/AuctionSystem.Api/ src/AuctionSystem.Api/
RUN dotnet publish src/AuctionSystem.Api/AuctionSystem.Api.csproj \
    -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

USER $APP_UID

ENTRYPOINT ["dotnet", "AuctionSystem.Api.dll"]
