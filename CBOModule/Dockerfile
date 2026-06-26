#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/core/aspnet:6.0-buster-slim AS base
RUN apt-get update && apt-get install -y libgdiplus
WORKDIR /app
EXPOSE 5007
ENV ASPNETCORE_URLS=http://*:5007

FROM mcr.microsoft.com/dotnet/core/sdk:6.0-buster AS build
WORKDIR /src
COPY ["CBOModule/CBOModule.csproj", "CBOModule/"]
RUN dotnet restore "CBOModule/CBOModule.csproj"
COPY . .
WORKDIR "/src/CBOModule"
RUN dotnet build "CBOModule.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CBOModule.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CBOModule.dll"]