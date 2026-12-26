
# 1. Build environment
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

# 2. Working directory inside container
WORKDIR /src

# 3. Copy solution and project files
COPY RagPipeline.sln ./

COPY RagPipeline.Api/RagPipeline.Api.csproj RagPipeline.Api/
COPY RagPipeline.Application/RagPipeline.Application.csproj RagPipeline.Application/
COPY RagPipeline.Infrastructure/RagPipeline.Infrastructure.csproj RagPipeline.Infrastructure/

# 4. Restore NuGet packages
RUN dotnet restore RagPipeline.sln

# 5. Copy remaining source code
COPY . .

# 6. Publish application
RUN dotnet publish RagPipeline.Api/RagPipeline.Api.csproj -c Release -o /app/publish

# 7. Runtime environment
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final

WORKDIR /app

# 8. Copy published application
COPY --from=build /app/publish .

# 9. Expose API port
EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:7080

# 10. Start application
ENTRYPOINT ["dotnet", "RagPipeline.Api.dll"]
