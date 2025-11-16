# Use the official .NET 6 SDK image to build the application
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /app

# Copy csproj and restore dependencies
COPY API/API.csproj ./API/
RUN dotnet restore ./API/API.csproj

# Copy everything else and build
COPY . .
WORKDIR /app/API
RUN dotnet build API.csproj -c Release -o /app/build

# Publish the application
RUN dotnet publish API.csproj -c Release -o /app/publish

# Use the official .NET 6 runtime image
FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS runtime
WORKDIR /app

# Create a non-root user
RUN groupadd -r datingapp && useradd -r -g datingapp datingapp

# Copy the published application
COPY --from=build /app/publish .

# Change ownership of the app directory
RUN chown -R datingapp:datingapp /app

# Switch to non-root user
USER datingapp

# Expose port
EXPOSE 80
EXPOSE 443

# Set the entry point
ENTRYPOINT ["dotnet", "API.dll"]