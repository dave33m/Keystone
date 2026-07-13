# Keystone

An order/payment engine for e-commerce, built as a real backend system rather than a CRUD demo: an
enforced order state machine, idempotent payments, and a double-entry ledger, on top of a clean,
provider-neutral persistence layer.

## Why

Most portfolio e-commerce projects are storefront clones. Keystone is the opposite bet: no UI, no
product catalog browsing -- just the hard part of commerce backends, done properly.

- **Order** is a real state machine (`Created -> AwaitingPayment -> Paid -> Fulfilled`, with
  `Cancelled`/`Refunded` branches), enforced by guard methods on the aggregate itself.
- **Payment** and **Inventory** contexts (in progress) will add idempotent payment processing and
  optimistic-concurrency stock reservation.
- **Ledger** (planned) will be an append-only double-entry ledger -- every money movement is a
  balanced debit/credit pair.

## Architecture

Clean/onion layering, four bounded contexts, plain services (no CQRS/mediator bus):

```
Controller -> Service -> Domain aggregate -> Repository
```

```
src/
  Keystone.Domain/          Aggregates, value objects, domain events. No external dependencies.
  Keystone.Application/     Services + interfaces (IOrderService, IOrderRepository, ...), DTOs.
  Keystone.Infrastructure/  EF Core DbContext, repositories, migrations.
  Keystone.Api/             Controllers, DI wiring, Serilog, health checks, Swagger.
tests/
  Keystone.Domain.Tests/        Pure unit tests, no DB.
  Keystone.Application.Tests/   Use-case tests with fakes.
  Keystone.IntegrationTests/    WebApplicationFactory + SQLite.
```

## Stack

- ASP.NET Core (.NET 10), C#
- EF Core 9 + SQLite for local dev; swaps to PostgreSQL for anything hosted
- Serilog (structured logging, correlation IDs), health checks, Swagger

## Running locally

```
dotnet ef database update --project src/Keystone.Infrastructure --startup-project src/Keystone.Api
dotnet run --project src/Keystone.Api
```

Swagger UI is available at `/swagger` in development. Health check at `/health`.

## Status

Core engine only, no UI yet. Order slice (state machine, API, persistence) is done. Payment,
Inventory, and Ledger contexts are next.
