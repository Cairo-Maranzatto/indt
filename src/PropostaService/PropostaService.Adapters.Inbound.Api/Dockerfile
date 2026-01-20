# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY SistemaGestaoSeguros.sln ./
COPY src/PropostaService/PropostaService.Adapters.Inbound.Api/PropostaService.Adapters.Inbound.Api.csproj src/PropostaService/PropostaService.Adapters.Inbound.Api/
COPY src/PropostaService/PropostaService.Application/PropostaService.Application.csproj src/PropostaService/PropostaService.Application/
COPY src/PropostaService/PropostaService.Domain/PropostaService.Domain.csproj src/PropostaService/PropostaService.Domain/
COPY src/PropostaService/PropostaService.Adapters.Outbound.Persistence/PropostaService.Adapters.Outbound.Persistence.csproj src/PropostaService/PropostaService.Adapters.Outbound.Persistence/
COPY src/PropostaService/PropostaService.Adapters.Outbound.Messaging/PropostaService.Adapters.Outbound.Messaging.csproj src/PropostaService/PropostaService.Adapters.Outbound.Messaging/

RUN dotnet restore src/PropostaService/PropostaService.Adapters.Inbound.Api/PropostaService.Adapters.Inbound.Api.csproj

COPY . .
RUN dotnet publish src/PropostaService/PropostaService.Adapters.Inbound.Api/PropostaService.Adapters.Inbound.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PropostaService.Adapters.Inbound.Api.dll"]
