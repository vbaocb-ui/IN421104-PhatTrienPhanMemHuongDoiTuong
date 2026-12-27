# ---- Stage 1: build ----
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

COPY EduHub.API/EduHub.API.csproj EduHub.API/
COPY EduHub.Application/EduHub.Application.csproj EduHub.Application/
COPY EduHub.Domain/EduHub.Domain.csproj EduHub.Domain/
COPY EduHub.Infrastructure/EduHub.Infrastructure.csproj EduHub.Infrastructure/

RUN dotnet restore EduHub.API/EduHub.API.csproj

COPY . .
RUN dotnet publish EduHub.API/EduHub.API.csproj -c Release -o /app/publish --no-restore

# ---- Stage 2: runtime ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "EduHub.API.dll"]
