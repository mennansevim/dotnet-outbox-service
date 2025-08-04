FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src

RUN apt-get update  --allow-releaseinfo-change
RUN apt-get install -qqy sqlite3 libsqlite3-dev

COPY . .
RUN dotnet restore "src/OutboxService.csproj"
RUN dotnet restore "tests/OutboxService.Tests.csproj"

RUN dotnet build "src/OutboxService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "src/OutboxService.csproj" -c Release -o /app/publish
 
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT [ "dotnet", "OutboxService.dll" ]



