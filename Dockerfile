# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["LLFS.LionsChat.API.sln", "./"]
COPY ["LLFS.LionsChat.API/LLFS.LionsChat.API.csproj", "LLFS.LionsChat.API/"]
COPY ["LLFS.LionsChat.Domain/LLFS.LionsChat.Domain.csproj", "LLFS.LionsChat.Domain/"]
COPY ["LLFS.LionsChat.Service/LLFS.LionsChat.Service.csproj", "LLFS.LionsChat.Service/"]
COPY ["LLFS.LionsChatApp.Application/LLFS.LionsChat.Application.csproj", "LLFS.LionsChatApp.Application/"]

# Restore dependencies
RUN dotnet restore "LLFS.LionsChat.API.sln"

# Copy the rest of the code
COPY . .

# Build the application
WORKDIR "/src/LLFS.LionsChat.API"
RUN dotnet build "LLFS.LionsChat.API.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "LLFS.LionsChat.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LLFS.LionsChat.API.dll"]
