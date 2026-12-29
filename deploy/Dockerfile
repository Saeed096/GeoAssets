# GeoAssets app image (T-01, D-001). Build context: the repository root.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY global.json Directory.Build.props ./
COPY src/GeoAssets.Web/GeoAssets.Web.csproj src/GeoAssets.Web/
RUN dotnet restore src/GeoAssets.Web/GeoAssets.Web.csproj
COPY src/ src/
# NDS CSS, fonts, images, language packs and JS bundles, served under /lib/nds/ (T-02, D-024).
COPY design-system/assets/ design-system/assets/
RUN dotnet publish src/GeoAssets.Web/GeoAssets.Web.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
# New volumes take the owner of these folders, so the non-root user can write to them (D-012, T-07).
RUN mkdir -p /data/photos /data/keys && chown $APP_UID /data/photos /data/keys && chmod 700 /data/keys
# Non-root user shipped with the .NET images (uid 1654).
USER $APP_UID
EXPOSE 8080 8443
ENTRYPOINT ["dotnet", "GeoAssets.Web.dll"]
