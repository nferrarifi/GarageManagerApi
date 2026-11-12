FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/GarageManagerApi/GarageManagerApi.csproj ./
RUN dotnet restore GarageManagerApi.csproj

COPY src/GarageManagerApi/ ./
RUN dotnet publish GarageManagerApi.csproj -c Release -o /publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /publish ./
EXPOSE 8080
ENTRYPOINT ["dotnet", "GarageManagerApi.dll"]