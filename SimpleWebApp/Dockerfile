FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

RUN mkdir SimpleWebApp
COPY . ./SimpleWebApp

RUN dotnet restore "SimpleWebApp/SimpleWebApp.csproj"

RUN dotnet publish "SimpleWebApp/SimpleWebApp.csproj" \
    -c Release \
    -o /app/publish

FROM base AS final
WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "SimpleWebApp.dll"]
