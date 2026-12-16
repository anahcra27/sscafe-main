
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy the complete repository
COPY . .

# Restore API Gateway and its project dependencies
RUN dotnet restore "Backend/SSCafe/SSCafe.APIGateway/SSCafe.APIGateway.csproj"

# Publish API Gateway
RUN dotnet publish "Backend/SSCafe/SSCafe.APIGateway/SSCafe.APIGateway.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:10000

EXPOSE 10000

ENTRYPOINT ["dotnet", "SSCafe.APIGateway.dll"]
