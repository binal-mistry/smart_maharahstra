#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/core/aspnet:3.1-buster-slim AS base
RUN apk add libgdiplus --repository http://dl-.alpinelinux.org/alpine/edge/testing/ 
RUN apk add ttf-freefont libssl1.1
WORKDIR /app
EXPOSE 5007
ENV ASPNETCORE_URLS=http://*:5007

FROM mcr.microsoft.com/dotnet/core/sdk:3.1-buster AS build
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