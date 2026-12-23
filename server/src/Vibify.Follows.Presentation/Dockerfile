# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/aspnet:11.0-alpine AS base
USER $APP_UID
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Directory.Packages.props", "."]
COPY ["Directory.Build.props", "."]
COPY ["Directory.Build.*.props", "./"]
COPY ["Directory.Build.targets", "."]
COPY ["nuget.config", "."]
COPY ["src/Vibify.Follows.Presentation/Vibify.Follows.Presentation.csproj", "src/Vibify.Follows.Presentation/"]
COPY ["src/Vibify.Follows.Application/Vibify.Follows.Application.csproj", "src/Vibify.Follows.Application/"]
COPY ["src/Vibify.Follows.Domain/Vibify.Follows.Domain.csproj", "src/Vibify.Follows.Domain/"]
COPY ["src/Vibify.Follows.Events/Vibify.Follows.Events.csproj", "src/Vibify.Follows.Events/"]
COPY ["src/Vibify.Follows.Infrastructure/Vibify.Follows.Infrastructure.csproj", "src/Vibify.Follows.Infrastructure/"]
RUN --mount=type=secret,id=vibify_packages_token,env=VIBIFY_PACKAGES_TOKEN dotnet restore "./src/Vibify.Follows.Presentation/Vibify.Follows.Presentation.csproj"
COPY . .
WORKDIR "/src/src/Vibify.Follows.Presentation"
RUN dotnet build "./Vibify.Follows.Presentation.csproj" -c $BUILD_CONFIGURATION --no-restore -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Vibify.Follows.Presentation.csproj" -c $BUILD_CONFIGURATION --no-restore -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Vibify.Follows.Presentation.dll"]
