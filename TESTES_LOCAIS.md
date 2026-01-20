# Testes locais (temporário)

Este arquivo serve apenas para facilitar testes durante o desenvolvimento. Não é o README definitivo.

## 1) Variáveis de ambiente (PowerShell)

Defina as variáveis abaixo na sessão do terminal.

### JWT

Sugestão (mínimo 32 caracteres):

```powershell
$env:JWT__Issuer="SistemaGestaoSeguros"
$env:JWT__Audience="SistemaGestaoSeguros"
$env:JWT__SigningKey="SGS_dev_signing_key_32+chars__CHANGE_ME_2026"
```

### Credenciais do endpoint de token

```powershell
$env:Auth__Username="dev"
$env:Auth__Password="dev123!"
```

### Banco (Supabase)

```powershell
# Use a mesma connection string que você já está usando:
# $env:ConnectionStrings__DefaultConnection="Host=...;Database=...;Username=...;Password=...;SSL Mode=Require;Trust Server Certificate=true"
```

## 2) Subir dependências

### RabbitMQ (bônus / etapa futura)

```powershell
docker compose up -d
```

Painel: http://localhost:15672 (guest/guest)

## 3) Rodar o PropostaService

Na raiz do repo:

```powershell
dotnet run --project .\src\PropostaService\PropostaService.Adapters.Inbound.Api\PropostaService.Adapters.Inbound.Api.csproj
```

Por padrão:
- Swagger: http://localhost:5098/swagger
- Health: http://localhost:5098/health

## 4) Obter token JWT

```powershell
$body = @{ username = $env:Auth__Username; password = $env:Auth__Password } | ConvertTo-Json
$tokenResponse = Invoke-RestMethod -Method Post -Uri "http://localhost:5098/auth/token" -ContentType "application/json" -Body $body
$token = $tokenResponse.access_token
```

## 5) Criar proposta

```powershell
$headers = @{ Authorization = "Bearer $token" }

$createBody = @{
  cpfCnpj = "12345678901"
  nomeSegurado = "Fulano de Tal"
  tipoSeguro = "Auto"
  valorCobertura = 10000.00
} | ConvertTo-Json

$proposta = Invoke-RestMethod -Method Post -Uri "http://localhost:5098/propostas" -Headers $headers -ContentType "application/json" -Body $createBody
$propostaId = $proposta.id
$proposta
```

## 6) Listar propostas

```powershell
Invoke-RestMethod -Method Get -Uri "http://localhost:5098/propostas?skip=0&take=10" -Headers $headers
```

## 7) Obter proposta por id

```powershell
Invoke-RestMethod -Method Get -Uri "http://localhost:5098/propostas/$propostaId" -Headers $headers
```

## 8) Alterar status (Aprovar/Rejeitar)

### Aprovar

```powershell
$approveBody = @{ status = 2 } | ConvertTo-Json
Invoke-RestMethod -Method Put -Uri "http://localhost:5098/propostas/$propostaId/status" -Headers $headers -ContentType "application/json" -Body $approveBody
```

### Rejeitar

```powershell
$rejectBody = @{ status = 3 } | ConvertTo-Json
Invoke-RestMethod -Method Put -Uri "http://localhost:5098/propostas/$propostaId/status" -Headers $headers -ContentType "application/json" -Body $rejectBody
```

## Observações

- `status` segue o enum do serviço:
  - `1` = EmAnalise
  - `2` = Aprovada
  - `3` = Rejeitada
- Antes de publicar no GitHub, troque os valores de `JWT__SigningKey` e credenciais de auth. Neste projeto, elas são propositalmente simples para atender o requisito de JWT sem aumentar o escopo.
