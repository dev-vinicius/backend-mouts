# Developer Evaluation - Sales API Implementation

This repository contains my implementation of the DeveloperStore sales API challenge. The goal was to build a complete CRUD API for sales records while respecting the existing project structure, DDD direction, SOLID principles, and the technology stack provided by the template.

The original challenge instructions were kept in [README-original.md](README-original.md).

## What Was Implemented

I implemented a complete Sales feature with:

- Sale creation, retrieval, listing, update, deletion and cancellation.
- Sale item cancellation.
- Quantity-based discount rules.
- Domain events for sale and item actions.
- PostgreSQL persistence with EF Core.
- MongoDB alternative persistence for sales and users.
- Redis caching for sales read operations.
- Unit of Work for controlled EF Core commits and transactions.
- Pagination, filtering and sorting for sales listing.
- Automatic PostgreSQL migrations on API startup.
- Docker Compose configuration using `.env` variables.
- JWT authorization for protected API routes.
- Unit tests for domain rules and application handlers.

## Project Structure

The implementation follows the existing layered architecture:

```text
template/backend/src
|-- Ambev.DeveloperEvaluation.Domain
|   |-- Entities
|   |   |-- Sale.cs
|   |   |-- SaleItem.cs
|   |-- Events
|   |   |-- SaleCreatedEvent.cs
|   |   |-- SaleModifiedEvent.cs
|   |   |-- SaleCancelledEvent.cs
|   |   |-- ItemCancelledEvent.cs
|   |-- Repositories
|   |   |-- ISaleRepository.cs
|   |   |-- IUnitOfWork.cs
|   |-- Validation
|       |-- SaleValidator.cs
|       |-- SaleItemValidator.cs
|
|-- Ambev.DeveloperEvaluation.Application
|   |-- Common/Caching
|   |   |-- ICacheService.cs
|   |-- Sales
|       |-- CreateSale
|       |-- GetSale
|       |-- GetSales
|       |-- UpdateSale
|       |-- DeleteSale
|       |-- CancelSale
|       |-- CancelSaleItem
|       |-- EventHandlers
|       |-- Common
|
|-- Ambev.DeveloperEvaluation.ORM
|   |-- Mapping
|   |-- Migrations
|   |-- Repositories
|   |   |-- SaleRepository.cs
|   |   |-- MongoSaleRepository.cs
|   |   |-- MongoUserRepository.cs
|   |-- MongoDb
|   |-- Cache
|   |-- UnitOfWork
|
|-- Ambev.DeveloperEvaluation.WebApi
|   |-- Features/Sales
|   |-- Extensions
|   |-- Middleware
|
|-- Ambev.DeveloperEvaluation.IoC
    |-- ModuleInitializers
```

This keeps responsibilities separated: domain rules stay in the domain, use-case orchestration stays in application handlers, persistence stays in infrastructure, and HTTP concerns stay in the WebApi project.

## Domain Model

`Sale` is the aggregate root and owns its `SaleItem` collection. I chose this structure because sale item rules directly affect the sale total, so the aggregate must protect those invariants.

The domain implements these business rules:

- Less than 4 identical items: no discount.
- 4 to 9 identical items: 10% discount.
- 10 to 20 identical items: 20% discount.
- More than 20 identical items: rejected by domain rule.

The discount logic lives in `SaleItem`, while `Sale` recalculates the total whenever items are added, updated, removed or cancelled. This keeps pricing behavior close to the data it protects.

The model also uses external identities and denormalized descriptions:

- `CustomerId` and `CustomerName`
- `BranchId` and `BranchName`
- `ProductId` and `ProductName`

I used this because the challenge states that cross-domain references should follow the External Identities pattern. A sale should keep the business snapshot from the moment of purchase instead of depending on live customer, branch or product aggregates from another bounded context.

## Application Layer

The Sales use cases are implemented with MediatR commands and handlers:

- `CreateSaleCommand`
- `GetSaleCommand`
- `GetSalesCommand`
- `UpdateSaleCommand`
- `DeleteSaleCommand`
- `CancelSaleCommand`
- `CancelSaleItemCommand`

I used one folder per use case to match the existing `Users` feature style. This keeps handlers small, focused and easy to test.

Each handler is responsible for orchestration only:

- Validate the command.
- Load or persist through `ISaleRepository`.
- Call domain methods to enforce business rules.
- Commit tracked persistence changes through `IUnitOfWork`.
- Map results with AutoMapper.
- Publish events or invalidate cache when necessary.

Business rules are not duplicated in controllers or repositories.

## Unit of Work

I implemented the Unit of Work pattern to avoid calling `SaveChangesAsync` inside repositories.

The contract lives in:

```text
Domain/Repositories/IUnitOfWork.cs
```

The EF Core implementation lives in:

```text
ORM/UnitOfWork/UnitOfWork.cs
```

Repositories now only add, update or remove tracked entities. Application handlers decide when a use case is complete and then call:

```csharp
await _unitOfWork.CommitAsync(cancellationToken);
```

I chose this approach because a use case can involve more than one repository operation. Saving inside each repository would create multiple commits and make transaction boundaries harder to reason about. With Unit of Work, the application layer can perform all changes first and commit once.

The EF implementation checks `ChangeTracker.HasChanges()` before opening a transaction. If there are no pending EF changes, it returns without hitting the database. When there are changes, it opens an EF transaction, executes `SaveChangesAsync`, commits on success and rolls back on failure.

This is especially useful because Sales and Users can run with either PostgreSQL or MongoDB:

- PostgreSQL uses EF Core tracking and commits through `UnitOfWork`.
- MongoDB writes are handled directly by Mongo repositories; the EF Unit of Work sees no tracked changes and performs no database work.

Events and cache invalidation happen only after the commit succeeds. This avoids publishing a `SaleCreated` event or invalidating cache for a write that failed to persist.

## API Layer

The HTTP API is implemented in `SalesController` under `WebApi/Features/Sales`.

Implemented endpoints:

```http
POST   /api/sales
GET    /api/sales
GET    /api/sales/{id}
PUT    /api/sales/{id}
DELETE /api/sales/{id}
PATCH  /api/sales/{id}/cancel
PATCH  /api/sales/{saleId}/items/{itemId}/cancel
```

The `GET /api/sales` endpoint supports:

- Pagination with `pageNumber` and `pageSize`.
- Filtering by sale number, customer name, branch name and cancellation status.
- Sorting by date, number, customer, branch or total.

I added this because pagination, filtering and sorting were part of the evaluation criteria, and because returning all sales at once would not scale well.

## Authentication and Authorization

The API uses JWT bearer authentication.

The public endpoints are:

```http
POST /api/auth
POST /api/users
```

I kept these public because a client needs to create an account and then authenticate before it can call protected routes.

All other routes require a valid bearer token:

```http
Authorization: Bearer {token}
```

Sale cancellation has an extra role rule:

```http
PATCH /api/sales/{id}/cancel
PATCH /api/sales/{saleId}/items/{itemId}/cancel
```

These routes require the authenticated user to have either the `Admin` or `Manager` role. I used `PATCH` because cancellation is a partial state transition on an existing sale instead of creating or replacing a resource.

The authorization rules are implemented with ASP.NET Core attributes:

- `[Authorize]` on protected controllers.
- `[AllowAnonymous]` on account creation and authentication.
- `[Authorize(Roles = "Admin,Manager")]` on sale cancellation actions.

## Persistence Strategy

The application depends on repository interfaces, not on a specific database. This lets the project support both PostgreSQL and MongoDB without changing controllers or handlers.

### PostgreSQL

PostgreSQL is the default provider.

It uses:

- EF Core.
- `DefaultContext`.
- `SaleConfiguration`.
- `SaleItemConfiguration`.
- `SaleRepository`.
- Migration `20260530000000_AddSales`.

I chose PostgreSQL as the default because sales are transactional records and fit well in a relational model, especially with sale items, unique sale numbers and referential integrity.

EF repositories do not call `SaveChangesAsync` directly. They rely on `IUnitOfWork` so each application use case controls the transaction boundary.

### MongoDB

MongoDB is implemented as an alternate repository provider for Sales and Users:

- `MongoSaleRepository`
- `MongoUserRepository`
- `MongoSaleDocument`
- `MongoUserDocument`
- `MongoDbOptions`

MongoDB can be selected with:

```env
DATABASE_PROVIDER=MongoDb
```

I implemented MongoDB to demonstrate non-relational database support while keeping the application layer unchanged. In this design, a sale is stored as a document with embedded items, which is a natural fit for aggregate persistence. Users are stored in a dedicated `users` collection so user creation, deletion and authentication also work when the MongoDB provider is selected.

## Automatic Migrations

PostgreSQL migrations run automatically when the API starts.

This is implemented in:

```text
WebApi/Extensions/DatabaseMigrationExtensions.cs
```

The migration step only runs when:

```env
DATABASE_PROVIDER=PostgreSql
```

It is skipped for MongoDB because MongoDB does not use EF migrations.

## Cache Strategy

Redis is used for read caching through `ICacheService`.

Cached operations:

- `GetSale`
- `GetSales`

Invalidated by:

- Create sale.
- Update sale.
- Delete sale.
- Cancel sale.
- Cancel sale item.

I used a versioned cache key strategy for sales lists. Instead of scanning Redis keys to delete every possible filtered list, write operations increment a `sales:version` key. New list reads use the new version and old cached entries expire naturally by TTL.

This keeps invalidation simple and avoids expensive Redis key scans.

The concrete Redis implementation lives in infrastructure:

```text
ORM/Cache/RedisCacheService.cs
```

The application layer only knows:

```text
Application/Common/Caching/ICacheService.cs
```

That keeps Redis out of the domain and controllers.

## Events

The following domain events were implemented:

- `SaleCreatedEvent`
- `SaleModifiedEvent`
- `SaleCancelledEvent`
- `ItemCancelledEvent`

They are published by application handlers after successful persistence. For now, event handlers log messages to the console.

I kept event classes in the Domain layer because they represent business facts. I kept event handlers in the Application layer because they represent what the application does after those facts occur.

This makes it easy to replace console logging with a message broker later without changing the domain model.

## Error Handling

I added API exception handling for common application errors:

- `KeyNotFoundException` returns `404`.
- `InvalidOperationException` returns `409`.
- `DomainException` returns `422`.
- FluentValidation errors return `400`.

This keeps API responses consistent and avoids exposing unhandled exceptions for expected business cases.

## Docker and Environment Variables

Docker Compose provides:

- Web API
- PostgreSQL
- MongoDB
- Redis

Secrets and connection strings are loaded from:

```text
template/backend/.env
```

The real `.env` file is ignored by Git. A safe template is provided:

```text
template/backend/.env.example
```

I chose this because committed `docker-compose.yml` and `appsettings.json` files should not contain real secrets. Docker Compose automatically reads `.env` when it is executed from the same folder as `docker-compose.yml`.

Run with:

```powershell
cd template/backend
docker compose up
```

or:

```powershell
cd template/backend
docker-compose up
```

depending on the Docker version installed.

## Configuration

Default provider:

```env
DATABASE_PROVIDER=PostgreSql
```

To use MongoDB for Sales:

```env
DATABASE_PROVIDER=MongoDb
```

Redis can be disabled with:

```env
CACHE_ENABLED=false
```

When Redis is disabled or no connection string is provided, the application uses `NullCacheService`, so handlers continue working without cache.

### Appsettings vs .env

I kept non-sensitive configuration in `appsettings.json` and moved secret-bearing values to `.env`.

The values kept in `appsettings.json` are:

- `Database:Provider`
- `MongoDb:DatabaseName`
- `MongoDb:SalesCollectionName`
- `MongoDb:UsersCollectionName`
- `Cache:Enabled`
- `Cache:SalesExpirationMinutes`

I chose this because these values describe how the application is organized, but they do not expose credentials. Keeping them in `appsettings.json` makes the expected infrastructure shape visible to reviewers and keeps repository configuration easy to understand.

The values kept in `.env` are:

- PostgreSQL password and connection string.
- MongoDB password and connection string.
- Redis password and connection string.
- JWT secret key.

These values can expose credentials, so they should not be committed. The real `.env` file is ignored by Git, while `.env.example` documents the variables required to run the project locally.

## Tests

The project includes unit tests for:

- Sale discount rules.
- Sale cancellation rules.
- Sale validation.
- Create sale handler.
- Update sale handler.
- Cancel sale handler.
- Cancel sale item handler.
- Get sales handler.
- Event publishing from handlers.
- Cache invalidation behavior from handlers.
- API mapping profiles.
- Authorization attributes for public, authenticated and role-restricted routes.

I used xUnit, NSubstitute, FluentAssertions and Bogus because they were already part of the project and align with the evaluation criteria.

## Validation and Build

The latest validation executed was:

```powershell
dotnet build Ambev.DeveloperEvaluation.sln --no-restore
dotnet test tests\Ambev.DeveloperEvaluation.Unit\Ambev.DeveloperEvaluation.Unit.csproj --no-restore
```

The solution built successfully and the unit test suite passed.

There is one existing warning about `AutoMapper 13.0.1` having a known vulnerability. I did not change that package because upgrading dependencies can have wider effects and should be handled as a separate dependency maintenance task.

## Why These Choices Were Made

I used DDD-style aggregate modeling because the sale total and discount rules are business invariants, not persistence details.

I used MediatR because the project already uses it and it keeps controllers thin while making each use case independently testable.

I used AutoMapper because it is already part of the template and reduces repetitive mapping between API, application and domain result models.

I used EF Core with PostgreSQL because it gives relational consistency, migrations and a clear schema for transactional sales data.

I recreate the migration files, because some fields of the User entity was missing.

I added MongoDB behind the same repository interface to demonstrate non-relational persistence without leaking database-specific decisions into the application layer.

I used Redis for read caching because sales listing can become expensive with pagination, filtering and sorting, especially when item data is included.

I used `.env` for local secrets because connection strings and passwords should not live in committed configuration files.

I kept domain events simple and logged to console because the challenge asked for event publishing as a differential but did not require a real broker.
