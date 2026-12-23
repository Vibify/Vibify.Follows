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
COPY ["src/Services/Follows/Vibify.Follows.Presentation/Vibify.Follows.Presentation.csproj", "src/Services/Follows/Vibify.Follows.Presentation/"]
COPY ["src/Common/Vibify.Common.Presentation/Vibify.Common.Presentation.csproj", "src/Common/Vibify.Common.Presentation/"]
COPY ["src/Common/Vibify.Common.Application/Vibify.Common.Application.csproj", "src/Common/Vibify.Common.Application/"]
COPY ["src/Common/Vibify.Common.Domain/Vibify.Common.Domain.csproj", "src/Common/Vibify.Common.Domain/"]
COPY ["src/Common/Vibify.Common.Events/Vibify.Common.Events.csproj", "src/Common/Vibify.Common.Events/"]
COPY ["src/Common/Vibify.Common.Infrastructure/Vibify.Common.Infrastructure.csproj", "src/Common/Vibify.Common.Infrastructure/"]
COPY ["src/Services/Follows/Vibify.Follows.Application/Vibify.Follows.Application.csproj", "src/Services/Follows/Vibify.Follows.Application/"]
COPY ["src/Services/Follows/Vibify.Follows.Domain/Vibify.Follows.Domain.csproj", "src/Services/Follows/Vibify.Follows.Domain/"]
COPY ["src/Services/Follows/Vibify.Follows.Events/Vibify.Follows.Events.csproj", "src/Services/Follows/Vibify.Follows.Events/"]
COPY ["src/Services/Identity/Vibify.Identity.Events/Vibify.Identity.Events.csproj", "src/Services/Identity/Vibify.Identity.Events/"]
COPY ["src/Services/Follows/Vibify.Follows.Infrastructure/Vibify.Follows.Infrastructure.csproj", "src/Services/Follows/Vibify.Follows.Infrastructure/"]
RUN dotnet restore "./src/Services/Follows/Vibify.Follows.Presentation/Vibify.Follows.Presentation.csproj"
COPY . .
WORKDIR "/src/src/Services/Follows/Vibify.Follows.Presentation"
RUN dotnet build "./Vibify.Follows.Presentation.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Vibify.Follows.Presentation.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Vibify.Follows.Presentation.dll"]
