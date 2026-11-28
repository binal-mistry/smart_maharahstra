#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/core/aspnet:3.1-buster-slim AS base

# Redirect to Debian archive repositories
RUN sed -i 's|http://deb.debian.org/debian|http://archive.debian.org/debian|g' /etc/apt/sources.list && \
    sed -i 's|http://deb.debian.org/debian-security|http://archive.debian.org/debian-security|g' /etc/apt/sources.list && \
    apt-get -o Acquire::Check-Valid-Until=false update && \
    apt-get install -y libgdiplus && \
    rm -rf /var/lib/apt/lists/*

RUN apt-get update && apt-get install -y libgdiplus
WORKDIR /app
EXPOSE 5007
ENV ASPNETCORE_URLS=http://*:5007

FROM mcr.microsoft.com/dotnet/core/sdk:3.1-buster AS build
#RUN sed -i 's|http://deb.debian.org/debian|http://archive.debian.org/debian|g' /etc/apt/sources.list && \
    #sed -i 's|http://deb.debian.org/debian-security|http://archive.debian.org/debian-security|g' /etc/apt/sources.list && \
    #apt-get -o Acquire::Check-Valid-Until=false update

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