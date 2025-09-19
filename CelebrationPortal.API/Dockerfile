# Stage 1: build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app
 
COPY CelebrationPortal.API.csproj ./
RUN dotnet restore CelebrationPortal.API.csproj
 
COPY . ./
RUN dotnet publish CelebrationPortal.API.csproj -c Release -o out
 
# Stage 2: runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/out ./
 
EXPOSE 5000
ENTRYPOINT ["dotnet", "CelebrationPortal.API.dll"]
 
 