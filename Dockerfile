
# Fase 1: bouw de applicatie
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY app/planner/ ./
RUN dotnet publish -c Release -o /app/publish

# Fase 2: voer de applicatie uit
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish ./

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "TinyBookshopPlanner.dll"]
