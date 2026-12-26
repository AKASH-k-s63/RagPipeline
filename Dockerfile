FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY RagPipeline.slnx ./
COPY RagPipeline.Api/RagPipeline.Api.csproj RagPipeline.Api/
COPY RagPipeline.Application/RagPipeline.Application.csproj RagPipeline.Application/
COPY RagPipeline.Infrastructure/RagPipeline.Infrastructure.csproj RagPipeline.Infrastructure/


RUN dotnet restore RagPipeline.slnx

COPY . .

RUN dotnet publish RagPipeline.Api/RagPipeline.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app

COPY --from=build /app/publish .
COPY --from=build /src/Documents /app/Documents
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:9080

ENTRYPOINT ["dotnet", "RagPipeline.Api.dll"]