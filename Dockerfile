FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Billify.Api/Billify.Api.csproj", "Billify.Api/"]
COPY ["Billify.Application/Billify.Application.csproj", "Billify.Application/"]
COPY ["Billify.Domain/Billify.Domain.csproj", "Billify.Domain/"]
COPY ["Billify.Infrastructure/Billify.Infrastructure.csproj", "Billify.Infrastructure/"]

RUN dotnet restore "Billify.Api/Billify.Api.csproj"

COPY . .
WORKDIR "/src/Billify.Api"
RUN dotnet build "Billify.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Billify.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_URLS=http://+:${PORT:-8080}
ENTRYPOINT ["dotnet", "Billify.Api.dll"]
