FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY . .

RUN dotnet nuget add source "https://nuget.pkg.github.com/alexanderghosh/index.json" --name github

RUN --mount=type=secret,id=nuget_token,required=true \
    NuGetPackageSourceCredentials_github="Username=alexanderghosh;Password=$(cat /run/secrets/nuget_token)" \
    dotnet restore MovieApp.Web/MovieApp.Web.csproj

RUN dotnet restore MovieApp.Web/MovieApp.Web.csproj

RUN dotnet publish MovieApp.Web/MovieApp.Web.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

RUN mkdir -p /data/blobs && chown $APP_UID:$APP_UID /data/blobs # give access to blob files on disk

COPY --from=build /app/publish .

USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "MovieApp.Web.dll"]
