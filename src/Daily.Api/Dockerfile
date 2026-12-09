FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY src/Daily.Api/Daily.Api.csproj src/Daily.Api/
COPY src/Daily.Application/Daily.Application.csproj src/Daily.Application/
COPY src/Daily.Domain/Daily.Domain.csproj src/Daily.Domain/
COPY src/Daily.Infrastructure/Daily.Infrastructure.csproj src/Daily.Infrastructure/
RUN dotnet restore src/Daily.Api/Daily.Api.csproj
COPY . .
WORKDIR /src/src/Daily.Api
RUN dotnet publish Daily.Api.csproj -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Daily.Api.dll"]
