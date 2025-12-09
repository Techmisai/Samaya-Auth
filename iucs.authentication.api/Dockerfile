#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 80


FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["iucs.authentication.api/iucs.authentication.api.csproj", "iucs.authentication.api/"]
COPY ["iucs.authentication.application/iucs.authentication.application.csproj", "iucs.authentication.application/"]
COPY ["iucs.authentication.domain/iucs.authentication.domain.csproj", "iucs.authentication.domain/"]
RUN dotnet restore "./iucs.authentication.api/iucs.authentication.api.csproj"
COPY . .
WORKDIR "/src/iucs.authentication.api"
RUN dotnet build "./iucs.authentication.api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./iucs.authentication.api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "iucs.authentication.api.dll"]
