FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS service
WORKDIR /app
COPY . /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://*:8080
ENTRYPOINT ["dotnet", "bin/Debug/net8.0/Phygital.UI.dll"]
