#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:3.1 AS base
WORKDIR /app
EXPOSE 5003
ENV ASPNETCORE_URLS=http://*:5003

FROM mcr.microsoft.com/dotnet/core/sdk:3.1-buster AS build
WORKDIR /src
COPY ["GrievanceMS/GrievanceMS.csproj", "GrievanceMS/"]
RUN dotnet restore "GrievanceMS/GrievanceMS.csproj"
COPY . .
WORKDIR "/src/GrievanceMS"
RUN dotnet build "GrievanceMS.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "GrievanceMS.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "GrievanceMS.dll"]