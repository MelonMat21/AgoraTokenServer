# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files first for layer-cached restore
COPY AgoraTokenServer.slnx ./
COPY AgoraTokenServer/AgoraTokenServer.csproj AgoraTokenServer/

RUN dotnet restore AgoraTokenServer/AgoraTokenServer.csproj

# Copy the rest of the source and publish a release build
COPY AgoraTokenServer/ AgoraTokenServer/

RUN dotnet publish AgoraTokenServer/AgoraTokenServer.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "AgoraTokenServer.dll"]
