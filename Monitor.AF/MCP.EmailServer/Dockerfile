FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY MCP.EmailServer.csproj .
RUN dotnet restore

COPY . .
RUN dotnet publish MCP.EmailServer.csproj \
    -c Release \
    --self-contained false \
    -p:PublishSingleFile=false \
    -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "MCP.EmailServer.dll"]