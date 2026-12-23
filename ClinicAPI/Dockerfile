FROM mcr.microsoft.com/dotnet/sdk:11.0@sha256:d50f6bd1a60bcc7a16eb0ea542e5663a7ddba5308a35f106c53e5c4465873831 AS build
WORKDIR /src

COPY ["Directory.Build.props", "Directory.Packages.props", "global.json", "./"]

COPY ["Domain/Domain.csproj", "Domain/"]
COPY ["Application/Application.csproj", "Application/"]
COPY ["Infrastructure/Infrastructure.csproj", "Infrastructure/"]
COPY ["Utils/Utils.csproj", "Utils/"]
COPY ["ClinicAPI/ClinicAPI.csproj", "ClinicAPI/"]

RUN --mount=type=cache,target=/root/.nuget/packages \
    dotnet restore "ClinicAPI/ClinicAPI.csproj"

COPY Domain/ Domain/
COPY Application/ Application/
COPY Infrastructure/ Infrastructure/
COPY Utils/ Utils/
COPY ClinicAPI/ ClinicAPI/

RUN --mount=type=cache,target=/root/.nuget/packages \
    dotnet publish "ClinicAPI/ClinicAPI.csproj" \
        --configuration Release \
        --no-restore \
        --no-self-contained \
        --output /app/publish \
        -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0-resolute-chiseled@sha256:a6fc620aae47a926d932f1e076c5f0e97028e39ae3619ddffb8bdc7570b163d4 AS final
WORKDIR /app

COPY --from=build /app/publish .

USER $APP_UID

EXPOSE 8080

ENTRYPOINT ["dotnet", "ClinicAPI.dll"]