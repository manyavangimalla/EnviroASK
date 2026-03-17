FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY EnviroAsk.API/EnviroAsk.API.csproj EnviroAsk.API/
COPY EnviroAsk.Tests/EnviroAsk.Tests.csproj EnviroAsk.Tests/
RUN dotnet restore EnviroAsk.API/EnviroAsk.API.csproj

COPY . .
WORKDIR /src
RUN dotnet publish EnviroAsk.API/EnviroAsk.API.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "EnviroAsk.API.dll"]
