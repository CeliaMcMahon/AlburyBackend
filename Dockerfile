FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY AlburyRefactor.sln ./
COPY AlburyRefactor.Api/AlburyRefactor.Api.csproj ./AlburyRefactor.Api/

RUN dotnet restore

COPY . .
RUN dotnet publish "AlburyRefactor.Api/AlburyRefactor.Api.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "AlburyRefactor.Api.dll"]
