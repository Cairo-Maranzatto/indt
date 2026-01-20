# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY SistemaGestaoSeguros.sln ./
COPY src/ContratacaoService/ContratacaoService.Adapters.Inbound.Api/ContratacaoService.Adapters.Inbound.Api.csproj src/ContratacaoService/ContratacaoService.Adapters.Inbound.Api/
COPY src/ContratacaoService/ContratacaoService.Application/ContratacaoService.Application.csproj src/ContratacaoService/ContratacaoService.Application/
COPY src/ContratacaoService/ContratacaoService.Domain/ContratacaoService.Domain.csproj src/ContratacaoService/ContratacaoService.Domain/
COPY src/ContratacaoService/ContratacaoService.Adapters.Outbound.Persistence/ContratacaoService.Adapters.Outbound.Persistence.csproj src/ContratacaoService/ContratacaoService.Adapters.Outbound.Persistence/
COPY src/ContratacaoService/ContratacaoService.Adapters.Outbound.Messaging/ContratacaoService.Adapters.Outbound.Messaging.csproj src/ContratacaoService/ContratacaoService.Adapters.Outbound.Messaging/

RUN dotnet restore src/ContratacaoService/ContratacaoService.Adapters.Inbound.Api/ContratacaoService.Adapters.Inbound.Api.csproj

COPY . .
RUN dotnet publish src/ContratacaoService/ContratacaoService.Adapters.Inbound.Api/ContratacaoService.Adapters.Inbound.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ContratacaoService.Adapters.Inbound.Api.dll"]
