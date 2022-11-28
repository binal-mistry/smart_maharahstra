#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:3.1 AS base
WORKDIR /app
EXPOSE 5002
ENV ASPNETCORE_URLS=http://*:5002

FROM mcr.microsoft.com/dotnet/core/sdk:3.1-buster AS build
WORKDIR /src
COPY ["IdentityManagementAPIs/IdentityManagementAPIs.csproj", "IdentityManagementAPIs/"]
RUN dotnet restore "IdentityManagementAPIs/IdentityManagementAPIs.csproj"
COPY . .
WORKDIR "/src/IdentityManagementAPIs"
RUN dotnet build "IdentityManagementAPIs.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "IdentityManagementAPIs.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "IdentityManagementAPIs.dll"]
#
#FROM mcr.microsoft.com/dotnet/core/sdk:3.1-buster AS build
#WORKDIR /src
#COPY . .
#WORKDIR "/src/DashboardMS"
#RUN dotnet restore "DashboardMS.csproj"
#
#RUN dotnet build "DashboardMS.csproj" -c Release -o /app/build
#
#FROM build AS publish
#RUN dotnet publish "DashboardMS.csproj" -c Release -o /app/publish
#
#FROM base AS final
#WORKDIR /app
#COPY --from=publish /app/publish .
#ENTRYPOINT ["dotnet", "DashboardMS.dll"]