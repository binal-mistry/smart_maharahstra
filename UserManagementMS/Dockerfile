#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:3.1 AS base
WORKDIR /app
EXPOSE 5004
ENV ASPNETCORE_URLS=http://*:5004

FROM mcr.microsoft.com/dotnet/core/sdk:3.1-buster AS build
WORKDIR /src
COPY ["UserManagementMS/UserManagementMS.csproj", "UserManagementMS/"]
RUN dotnet restore "UserManagementMS/UserManagementMS.csproj"
COPY . .
WORKDIR "/src/UserManagementMS"
RUN dotnet build "UserManagementMS.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "UserManagementMS.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "UserManagementMS.dll"]