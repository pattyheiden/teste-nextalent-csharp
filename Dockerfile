FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/NextTalent.Api/NextTalent.Api.csproj src/NextTalent.Api/
RUN dotnet restore src/NextTalent.Api/NextTalent.Api.csproj
COPY src/NextTalent.Api/ src/NextTalent.Api/
RUN dotnet publish src/NextTalent.Api/NextTalent.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8082
COPY --from=build /app/publish .
EXPOSE 8082
ENTRYPOINT ["dotnet", "NextTalent.Api.dll"]
