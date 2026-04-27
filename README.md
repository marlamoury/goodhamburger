# GoodHamburger

Sistema para registrar pedidos de lanchonete (desafio técnico) com **Backend (API .NET)** e **Frontend (Blazor)**.

## Estrutura

- `backend/`: API REST + camadas (DDD/Clean Architecture) + testes
- `frontend/`: Blazor WebAssembly consumindo a API

## Como rodar

### Backend (API)

#### In-memory (padrão)
Por padrão, a API sobe com repositórios **in-memory** (não precisa de banco).

```bash
dotnet run --project backend/src/GoodHamburger.Api/GoodHamburger.Api.csproj
```

- A URL (porta) aparece no terminal (ex.: `http://localhost:5058`)
- **Swagger**: `http://localhost:5058/swagger` (ajuste para a porta exibida)

#### SQL Server + EF Core (opcional)
Configure a connection string em `backend/src/GoodHamburger.Api/appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "SqlServer": "Server=localhost;Database=GoodHamburger;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

Ao informar `ConnectionStrings:SqlServer`, a API troca automaticamente para repositórios **EF Core + SQL Server**.

##### Migrations
O repositório já inclui a migration inicial em `backend/src/GoodHamburger.Infrastructure/Persistence/Ef/Migrations`.

Para aplicar no banco:

```bash
cd backend
dotnet tool restore

# opcional: usar env var (substitui appsettings)
setx GOODHAMBURGER_SQLSERVER "Server=localhost;Database=GoodHamburger;Trusted_Connection=True;TrustServerCertificate=True"

dotnet tool run dotnet-ef database update ^
  -p src/GoodHamburger.Infrastructure/GoodHamburger.Infrastructure.csproj ^
  -s src/GoodHamburger.Api/GoodHamburger.Api.csproj ^
  -c GoodHamburger.Infrastructure.Persistence.Ef.GoodHamburgerDbContext
```

### Frontend (Blazor)

O frontend lê a URL da API em `frontend/GoodHamburger.Frontend/wwwroot/appsettings.json`:

```json
{
  "Api": { "BaseUrl": "http://localhost:5058/" }
}
```

Rodar:

```bash
dotnet run --project frontend/GoodHamburger.Frontend
```

O terminal mostra a URL (ex.: `http://localhost:5238`).

## Endpoints (Backend)

- **Cardápio**
  - `GET /menu`: lista itens do cardápio
  - `PUT /menu/{code}`: cria/atualiza item
  - `DELETE /menu/{code}`: remove item

- **Regras de desconto**
  - `GET /discount-rules`: lista regras
  - `POST /discount-rules`: cria regra
  - `PUT /discount-rules/{id}`: atualiza regra
  - `DELETE /discount-rules/{id}`: remove regra

- **Pedidos**
- `POST /orders`: cria pedido
- `GET /orders`: lista pedidos
- `GET /orders/{id}`: consulta por id
- `PUT /orders/{id}`: atualiza pedido
- `DELETE /orders/{id}`: remove pedido

## Regras de negócio (descontos)

- As regras podem ser mantidas via `discount-rules`. Por padrão, o sistema começa com:
  - Sanduíche + batata + refrigerante: **20%**
  - Sanduíche + refrigerante: **15%**
  - Sanduíche + batata: **10%**
- Regras de validação:
  - Cada pedido deve ter **exatamente 1 sanduíche**
  - No máximo **1 batata** e **1 refrigerante**
  - Itens duplicados retornam erro claro

## Testes

```bash
dotnet test backend/GoodHamburger.sln -c Release
```

## Observações

- Persistência atual: **in-memory** (simples para o desafio e fácil de trocar via repositórios do `Application`).
- Implementação de persistência **SQL Server + EF Core** já está no `Infrastructure` (DbContext + repos). Falta apenas rodar migrations (se desejar).
- `NuGet.Config` na raiz força `nuget.org` para evitar feeds internos não acessíveis.

