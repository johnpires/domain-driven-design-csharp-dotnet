# Order Platform — Domain-Driven Design com C# e .NET

Projeto prático do curso **Domain-Driven Design com C# e .NET** da plataforma DestinoDev.

## Sobre o Projeto

Sistema de Gestão de Pedidos construído com **Domain-Driven Design (DDD)**, demonstrando:

- **Bounded Contexts** separados: Orders, Inventory
- **Aggregates ricos** com invariantes protegidas
- **Domain Events** com Outbox Pattern
- **CQRS** com Commands e Queries via MediatR
- **Repositories** com Entity Framework Core
- **Anti-Corruption Layer** para integrações externas
- **Testes unitários** do domínio sem dependências externas

## Tecnologias

- **.NET 8** — plataforma principal
- **C# 12** — linguagem
- **Entity Framework Core 8** — ORM / persistência
- **MediatR 12** — padrão Mediator (Commands, Queries, Domain Events)
- **FluentValidation 11** — validação de Commands
- **SQL Server / SQLite** — banco de dados (configurável)
- **xUnit + FluentAssertions** — testes

## Estrutura da Solution

```
OrderPlatform.sln
├── src/
│   ├── Orders/
│   │   ├── Orders.Domain/          ← Entities, Aggregates, Value Objects, Events
│   │   ├── Orders.Application/     ← Commands, Queries, Handlers, Behaviors
│   │   └── Orders.Infrastructure/  ← EF Core, Repositories, Outbox
│   ├── Inventory/
│   │   └── Inventory.Domain/       ← StockItem Aggregate
│   └── OrderPlatform.API/          ← Controllers, Middleware, DI
└── tests/
    └── Orders.Domain.Tests/        ← Unit tests do domínio
```

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (local, Docker ou Azure) **ou** SQLite para desenvolvimento

## Como Executar

### 1. Clone o repositório

```bash
git clone https://github.com/seu-usuario/order-platform-ddd.git
cd order-platform-ddd
```

### 2. Configure as variáveis de ambiente

```bash
cp .env.example .env
# Edite .env com sua connection string
```

### 3. Execute as migrations

```bash
dotnet ef database update \
  --project src/Orders/Orders.Infrastructure \
  --startup-project src/OrderPlatform.API
```

### 4. Inicie a API

```bash
dotnet run --project src/OrderPlatform.API
```

A API estará disponível em `https://localhost:5001` com Swagger em `/swagger`.

## Executando os Testes

```bash
# Todos os testes
dotnet test

# Apenas testes de domínio
dotnet test tests/Orders.Domain.Tests

# Com relatório de cobertura
dotnet test --collect:"XPlat Code Coverage"
```

## Endpoints Principais

| Método | Rota | Descrição |
|--------|------|-----------|
| POST | `/api/orders` | Criar e confirmar pedido |
| GET | `/api/orders/{id}` | Buscar pedido por ID |
| GET | `/api/orders/customer/{customerId}` | Listar pedidos do cliente |
| DELETE | `/api/orders/{id}` | Cancelar pedido |
| PATCH | `/api/orders/{id}/ship` | Marcar como enviado |
| PATCH | `/api/orders/{id}/deliver` | Marcar como entregue |

## Fluxo de um Pedido

```
Draft → Confirmed → Processing → Shipped → Delivered
                ↘                         ↗
                 ← ← ← Cancelled ← ← ← ←
```

## Conceitos DDD Demonstrados

- `Order` como **Aggregate Root** com ciclo de vida completo
- `OrderItem` como **Entity interna** do Aggregate
- `Money` e `Address` como **Value Objects** imutáveis
- `OrderConfirmedEvent` como **Domain Event** publicado via Outbox
- `IOrderRepository` como **abstração de persistência** no domínio
- `PlaceOrderCommandHandler` como **Application Service**
- `StockItem` como Aggregate do contexto de **Inventory**
- Comunicação entre contextos via **Integration Events**

## Estrutura de Pastas Detalhada

```
src/Orders/Orders.Domain/
├── Common/
│   ├── Entity.cs
│   ├── AggregateRoot.cs
│   ├── ValueObject.cs
│   ├── DomainException.cs
│   └── IDomainEvent.cs
├── Shared/ValueObjects/
│   ├── Money.cs
│   └── Address.cs
└── Orders/
    ├── Order.cs
    ├── OrderItem.cs
    ├── OrderStatus.cs
    ├── IOrderRepository.cs
    └── Events/
        ├── OrderConfirmedEvent.cs
        ├── OrderCancelledEvent.cs
        ├── OrderShippedEvent.cs
        └── OrderDeliveredEvent.cs
```

## Licença

MIT — livre para uso educacional e comercial.
