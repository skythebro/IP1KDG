# Use the official image as a parent image.
FROM mcr.microsoft.com/dotnet/sdk:8.0-buster-slim AS build-env
WORKDIR /app

# Copy the files from your host to your current location.
COPY ./Phygital.UI/ ./Phygital.UI/
COPY ./Phygital.BL/ ./Phygital.BL/
COPY ./Phygital.DAL/ ./Phygital.DAL/
COPY ./Phygital.Domain/ ./Phygital.Domain/

# Set the working directory to the UI project directory
WORKDIR /app/Phygital.UI

# Run the command inside your image filesystem.
RUN dotnet restore
RUN dotnet publish -c Release -o out

# Use ASP.NET Core runtime image as base image for runtime environment
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Copy the build output from the build environment
COPY --from=build-env /app/Phygital.UI/out .

# Expose port and define environment variables for Redis connection
EXPOSE 80
ENV REDIS_HOST=localhost
ENV REDIS_PORT=6379

# Run the specified command within the container.
ENTRYPOINT ["dotnet", "Phygital.UI.dll"]