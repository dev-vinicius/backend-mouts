# Developer Evaluation - Sales API

This repository contains the implemented backend challenge. The original challenge instructions were preserved in [README-original.md](README-original.md).

## Overview

The project implements a sales management API using .NET 8, DDD-oriented layering, use-case organization with MediatR, EF Core with PostgreSQL, optional MongoDB repositories, Redis cache, JWT authentication, role-based authorization, and automated tests.

## Implemented Scope

- Sales aggregate with items, discount rules, cancellation rules, validation, and domain events.
- User creation, authentication, get, and delete flows.
- REST API with pagination, filtering, sorting, standardized responses, and Swagger JWT support.
- PostgreSQL persistence with EF Core mappings, migrations, automatic migration execution, and Unit of Work.
- MongoDB repository implementations for sales and users, configurable through application settings.
- Redis cache for sales queries using versioned cache keys and invalidation on write operations.
- Unit, integration, and functional test projects.
- Docker Compose setup for API, PostgreSQL, MongoDB, and Redis.

## Architecture

- `Domain`: entities, enums, validators, domain events, and repository contracts.
- `Application`: MediatR commands/queries, handlers, DTOs, AutoMapper profiles, cache abstractions, and event handlers.
- `ORM`: EF Core context/mappings, PostgreSQL repositories, MongoDB repositories, Redis cache service, and Unit of Work.
- `WebApi`: controllers, request/response contracts, authentication, authorization, Swagger, middleware, and startup extensions.
- `IoC`: dependency injection registration for application, infrastructure, persistence, cache, and security services.

This keeps business rules in the domain/application layers and infrastructure details behind abstractions.

## Business Rules

Sale items apply the required discount policy:

- Fewer than 4 identical items: no discount.
- From 4 to 9 identical items: 10% discount.
- From 10 to 20 identical items: 20% discount.
- More than 20 identical items: rejected by validation.

Sales store denormalized customer, branch, and product snapshot fields. This preserves the sale history even if external catalog/customer data changes later.

## API and Security

Public endpoints:

- `POST /api/users`
- `POST /api/auth`

Authenticated endpoints:

- `GET /api/users/{id}`
- `DELETE /api/users/{id}`
- `POST /api/sales`
- `GET /api/sales`
- `GET /api/sales/{id}`
- `PUT /api/sales/{id}`
- `DELETE /api/sales/{id}`

Admin or Manager only:

- `PATCH /api/sales/{id}/cancel`
- `PATCH /api/sales/{saleId}/items/{itemId}/cancel`

Swagger is configured with Bearer authentication. After logging in, paste the JWT into Swagger's `Authorize` dialog.

## Persistence and Cache

PostgreSQL is the primary relational database and uses EF Core migrations. The API checks pending migrations on startup and applies only the migrations that have not been executed yet.

MongoDB repositories are also implemented for users and sales to demonstrate non-relational persistence. Collection names are in `appsettings.json` because they are non-sensitive deployment configuration.

Redis is used for sales query caching. Cache keys include the sales query parameters plus a `sales:version` value. Write operations increment this version, which invalidates old cached query results without deleting every individual key.

## Configuration

Sensitive values are loaded from `.env` and should not be committed:

- Database passwords.
- PostgreSQL connection string.
- MongoDB connection string.
- Redis connection string.
- JWT secret key.

Non-sensitive values stay in `appsettings.json`:

- Database provider selection.
- MongoDB database and collection names.
- Redis cache enabled flag and TTL.
- JWT issuer, audience, and expiration.

Use [template/backend/.env.example](template/backend/.env.example) as the reference for local configuration.

## Run With Docker

```powershell
cd template/backend
docker compose up --build
```

Useful URLs:

- Swagger: `http://localhost:8080/swagger`
- Health check: `http://localhost:8080/health`

If your Docker version uses the legacy command, run `docker-compose up --build`.

## Migrations

The API applies pending PostgreSQL migrations automatically on startup.

Manual EF Core commands:

```powershell
cd template/backend
dotnet tool install --global dotnet-ef
dotnet ef migrations add MigrationName --project src/Ambev.DeveloperEvaluation.ORM --startup-project src/Ambev.DeveloperEvaluation.WebApi --context DefaultContext --output-dir Migrations
dotnet ef database update --project src/Ambev.DeveloperEvaluation.ORM --startup-project src/Ambev.DeveloperEvaluation.WebApi --context DefaultContext
```

The initial migration was intentionally rewritten to include the complete current model, including the missing user fields and sales tables.

## Tests

Run all tests:

```powershell
cd template/backend
dotnet test Ambev.DeveloperEvaluation.sln --no-restore
```

Run by test level:

```powershell
dotnet test tests/Ambev.DeveloperEvaluation.Unit/Ambev.DeveloperEvaluation.Unit.csproj --no-restore
dotnet test tests/Ambev.DeveloperEvaluation.Integration/Ambev.DeveloperEvaluation.Integration.csproj --no-restore
dotnet test tests/Ambev.DeveloperEvaluation.Functional/Ambev.DeveloperEvaluation.Functional.csproj --no-restore
```

Test coverage includes:

- Domain entity behavior and validation.
- Application handlers with mocked dependencies.
- AutoMapper profiles.
- PostgreSQL repositories.
- MongoDB repositories.
- Redis cache service.
- Functional API behavior using `WebApplicationFactory`.

Integration tests expect Docker services or equivalent local services to be available.

## Reviewer Notes

- Events currently log to the console through application-layer handlers, which keeps the domain independent from infrastructure.
- Unit of Work centralizes `SaveChangesAsync` and transaction handling for EF Core commands.
- The real `.env` file is intentionally ignored by Git.
- A NuGet warning may appear for `AutoMapper 13.0.1`; it was kept because newer versions are paid.
