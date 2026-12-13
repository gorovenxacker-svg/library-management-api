FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /source

COPY src/Library.Api/Library.Api.csproj src/Library.Api/
COPY src/Library.Core/Library.Core.csproj src/Library.Core/
COPY src/Library.Infrastructure/Library.Infrastructure.csproj src/Library.Infrastructure/
RUN dotnet restore src/Library.Api/Library.Api.csproj

COPY src/ src/
RUN dotnet publish src/Library.Api/Library.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Library.Api.dll"]