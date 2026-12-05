FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER app
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["src/shared/Shared.Common.csproj", "src/shared/"]
COPY ["src/services/OrderService/OrderService.API/OrderService.API.csproj", "src/services/OrderService/OrderService.API/"]
COPY ["src/services/OrderService/OrderService.Application/OrderService.Application.csproj", "src/services/OrderService/OrderService.Application/"]
COPY ["src/services/OrderService/OrderService.Domain/OrderService.Domain.csproj", "src/services/OrderService/OrderService.Domain/"]
COPY ["src/services/OrderService/OrderService.Infrastructure/OrderService.Infrastructure.csproj", "src/services/OrderService/OrderService.Infrastructure/"]
COPY ["src/services/OrderService/OrderService.Mapper/OrderService.Mapper.csproj", "src/services/OrderService/OrderService.Mapper/"]

RUN dotnet restore "src/services/OrderService/OrderService.API/OrderService.API.csproj"

COPY . .
WORKDIR "/src/src/services/OrderService/OrderService.API"
RUN dotnet build "OrderService.API.csproj" -c $BUILD_CONFIGURATION -o /app/build --no-restore

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "OrderService.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false --no-restore

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OrderService.API.dll"]
