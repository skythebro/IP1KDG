FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release

WORKDIR /src
COPY ["UI.MVC/UI.MVC.csproj", "UI.MVC/"]
COPY ["BL/BL.csproj", "BL/"]
COPY ["DAL/DAL.csproj", "DAL/"]
COPY ["Domain/Domain.csproj", "Domain/"]
RUN dotnet restore "UI.MVC/UI.MVC.csproj"
COPY . .
WORKDIR "/src/UI.MVC"
RUN apt-get update
RUN apt-get install npm nodejs -y
RUN dotnet build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "UI.MVC.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "UI.MVC.dll"]
