# Stage 1: Build the application
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build-env
WORKDIR /app

# Install Node.js and npm
RUN apt-get update && \
    apt-get install -y curl && \
    curl -fsSL https://deb.nodesource.com/setup_16.x | bash - && \
    apt-get install -y nodejs && \
    npm --version && \
    node --version

# Copy the package.json file from your host to your current location.
COPY package.json .

# Run npm install in the app directory.
RUN npm install

# Copy the rest of your app's source code from your host to your image filesystem.
COPY ./Phygital.UI/ ./Phygital.UI/
COPY ./Phygital.BL/ ./Phygital.BL/
COPY ./Phygital.DAL/ ./Phygital.DAL/
COPY ./Phygital.Domain/ ./Phygital.Domain/

# Set the working directory to the UI project directory
WORKDIR /app/Phygital.UI

# Run the command inside your image filesystem.
RUN dotnet restore
RUN npm run build
RUN dotnet publish -c Release -o out

# Stage 2: Runtime image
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