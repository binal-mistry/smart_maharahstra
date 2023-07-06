#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/core/aspnet:3.1-buster-slim AS base
WORKDIR /app
EXPOSE 5008
ENV ASPNETCORE_URLS=http://*:5008

FROM mcr.microsoft.com/dotnet/core/sdk:3.1-buster AS build
WORKDIR /src
COPY ["TrainingModule/TrainingModule.csproj", "TrainingModule/"]
RUN dotnet restore "TrainingModule/TrainingModule.csproj"
COPY . .
WORKDIR "/src/TrainingModule"
RUN dotnet build "TrainingModule.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "TrainingModule.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TrainingModule.dll"]