# Use the official ASP.NET Core runtime as a base image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Use the SDK image to build the application
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy the project file and restore dependencies
COPY ["src/Project04.API/Project04.API.csproj", "src/Project04.API/"]
RUN dotnet restore "./src/Project04.API/Project04.API.csproj"

# Copy the remaining source code
COPY . .
WORKDIR "/src/src/Project04.API"

# Build the application
RUN dotnet build "./Project04.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish the application ready for deployment
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Project04.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Build runtime image
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Project04.API.dll"]
