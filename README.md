# SistemaGestaoSeguros (PropostaService + ContratacaoService)

Sistema de seguros em **.NET 8** com **2 microservices**, seguindo princípios de **DDD**, **Arquitetura Hexagonal (Ports & Adapters)** e práticas de **Clean Code**.

- **PropostaService**: cria propostas e permite alteração de status.
- **ContratacaoService**: cria contratações **somente** quando a proposta estiver **Aprovada**.

Comunicação entre serviços:
- **Assíncrona (RabbitMQ)**: `PropostaService` publica evento `PropostaStatusAlterado` via **Outbox**; `ContratacaoService` consome e mantém uma projeção (`propostas_status_cache`).
- **Síncrona (fallback HTTP)**: se o status não estiver no cache, `ContratacaoService` consulta o `PropostaService` via HTTP e atualiza o cache.

Persistência:
- PostgreSQL (Docker)

## Benefícios (alinhados ao objetivo do teste)

- **Arquitetura Hexagonal (Ports & Adapters)**
  - Regras de negócio isoladas em **Domain/Application**.
  - Integrações (DB, RabbitMQ, HTTP, API) em **Adapters**, facilitando evolução e manutenção.

- **Microserviços de verdade, com baixo acoplamento**
  - `PropostaService` e `ContratacaoService` são independentes e se comunicam por integração.
  - Cada serviço tem seu próprio schema no mesmo PostgreSQL (`propostas` e `contratacoes`).

- **Banco relacional + migrations versionadas**
  - Estrutura do banco reproduzível em qualquer máquina/ambiente via **EF Core migrations**.
  - Migrations podem ser aplicadas automaticamente no container (`RUN_MIGRATIONS=true`).

- **Integração resiliente entre serviços (mensageria + fallback HTTP)**
  - `PropostaService` publica eventos de mudança de status via **Outbox** (mais confiabilidade no publish).
  - `ContratacaoService` mantém cache local (`propostas_status_cache`) e também usa **fallback HTTP** se necessário.

- **Segurança compatível com o escopo**
  - APIs protegidas com **JWT** e `Swagger` configurado para `Authorize`.
  - Endpoint `/auth/token` simples (usuário/senha via config) apenas para cumprir o requisito sem ampliar escopo.

- **Testes automatizados**
  - Casos de uso do `ContratacaoService` cobertos por **xUnit**, validando regras principais (aprovação, duplicidade, fallback).

## Como rodar (100% Docker)

### 1) Configurar variáveis

Copie o exemplo e preencha valores:

```bash
copy .env.docker.example .env
```

Edite o `.env` e defina pelo menos:
- `JWT__SigningKey` (**mínimo 32 caracteres**)
- `Auth__Username` / `Auth__Password`

### 2) Subir tudo

```bash
docker compose up -d --build
```

Serviços:
- PropostaService Swagger: `http://localhost:5098/swagger`
- ContratacaoService Swagger: `http://localhost:5099/swagger`
- RabbitMQ Management: `http://localhost:15672` (guest/guest)

## Autenticação (JWT)

Ambos os serviços expõem:
- `POST /auth/token` (público) -> retorna `access_token`
- Demais endpoints exigem `Authorization: Bearer <token>`

Exemplo (PowerShell):

```powershell
$body = @{ username = $env:Auth__Username; password = $env:Auth__Password } | ConvertTo-Json
$tokenResponse = Invoke-RestMethod -Method Post -Uri "http://localhost:5098/auth/token" -ContentType "application/json" -Body $body
$token = $tokenResponse.access_token
$headers = @{ Authorization = "Bearer $token" }
```

## Fluxo de ponta a ponta (smoke)

### 1) Criar proposta

```powershell
$createBody = @{
  cpfCnpj = "12345678901"
  nomeSegurado = "Fulano de Tal"
  tipoSeguro = "Auto"
  valorCobertura = 10000.00
} | ConvertTo-Json

$proposta = Invoke-RestMethod -Method Post -Uri "http://localhost:5098/propostas" -Headers $headers -ContentType "application/json" -Body $createBody
$propostaId = $proposta.id
```

### 2) Aprovar proposta

`PropostaStatus`:
- `1` = EmAnalise
- `2` = Aprovada
- `3` = Rejeitada

```powershell
$approveBody = @{ status = 2 } | ConvertTo-Json
Invoke-RestMethod -Method Put -Uri "http://localhost:5098/propostas/$propostaId/status" -Headers $headers -ContentType "application/json" -Body $approveBody
```

### 3) Criar contratação

```powershell
$tokenResponse2 = Invoke-RestMethod -Method Post -Uri "http://localhost:5099/auth/token" -ContentType "application/json" -Body $body
$token2 = $tokenResponse2.access_token
$headers2 = @{ Authorization = "Bearer $token2" }

$contrBody = @{ propostaId = $propostaId } | ConvertTo-Json
$contr = Invoke-RestMethod -Method Post -Uri "http://localhost:5099/contratacoes" -Headers $headers2 -ContentType "application/json" -Body $contrBody
$contr
```

## Testes automatizados

```bash
dotnet test
```

## Observações

- O `docker-compose.yml` aplica migrations automaticamente com `RUN_MIGRATIONS=true`.
- O arquivo `.env` **não deve** ser commitado (está ignorado no `.gitignore`).
