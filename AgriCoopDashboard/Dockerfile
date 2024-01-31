#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:3.1 AS base
WORKDIR /app
EXPOSE 5009
ENV ASPNETCORE_URLS=http://*:5009
#
#EXPOSE 80
#EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:3.1 AS build
WORKDIR /src
COPY ["AgriCoopDashboard/AgriCoopDashboard.csproj", "AgriCoopDashboard/"]
RUN dotnet restore "AgriCoopDashboard/AgriCoopDashboard.csproj"
COPY . .
WORKDIR "/src/AgriCoopDashboard"
RUN dotnet build "AgriCoopDashboard.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AgriCoopDashboard.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AgriCoopDashboard.dll"]