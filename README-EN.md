# Developer Evaluation - Sales API

This repository contains the backend challenge implementation. The original challenge instructions were preserved in [README-original.md](README-original.md).

## Overview

The project implements a sales management API using .NET 8, DDD-oriented layer separation, use-case organization with MediatR, EF Core with PostgreSQL, optional MongoDB repositories, Redis cache, JWT authentication, role-based authorization, and automated tests.

## Implemented Scope

- Sales aggregate with items, discount rules, cancellation rules, validation, and domain events.
- User creation, authentication, retrieval, and deletion flows.
- REST API with pagination, filtering, sorting, standardized responses, and JWT support in Swagger.
- PostgreSQL persistence with EF Core mappings, migrations, automatic migration execution, and Unit of Work.
- MongoDB repositories for sales and users, configurable through `appsettings.json`.
- Redis cache for sales queries using versioned keys and invalidation on write operations.
- Unit, integration, and functional test projects.
- Docker Compose for API, PostgreSQL, MongoDB, and Redis.

## Architecture

- `Domain`: entities, enums, validators, domain events, and repository contracts.
- `Application`: MediatR commands/queries, handlers, DTOs, AutoMapper profiles, cache abstractions, and event handlers.
- `ORM`: EF Core context and mappings, PostgreSQL repositories, MongoDB repositories, Redis service, and Unit of Work.
- `WebApi`: controllers, request/response contracts, authentication, authorization, Swagger, middleware, and startup extensions.
- `IoC`: dependency injection registration for application, infrastructure, persistence, cache, and security.

This structure keeps business rules in the `Domain` and `Application` layers, while infrastructure details stay behind abstractions.

## Business Rules

Sale items apply the required discount policy:

- Fewer than 4 identical items: no discount.
- From 4 to 9 identical items: 10% discount.
- From 10 to 20 identical items: 20% discount.
- More than 20 identical items: rejected by validation.

Sales store denormalized snapshots of customer, branch, and product data. This preserves the sale history even if external catalog, customer, or branch data changes later.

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
- `PATCH /api/sales/{id}/cancel`
- `PATCH /api/sales/{saleId}/items/{itemId}/cancel`

Only `Admin` or `Manager`:

- `DELETE /api/sales/{id}`

Swagger is configured with Bearer authentication. After authenticating, provide the JWT in the `Authorize` option.

## Persistence and Cache

PostgreSQL is the main relational database and uses EF Core migrations. On startup, the API checks for pending migrations and applies only the ones that have not been executed yet.

MongoDB was also implemented for users and sales to demonstrate non-relational persistence support. Collection names are stored in `appsettings.json` because they are non-sensitive configuration values.

Redis is used to cache sales queries. Keys include the query parameters and the `sales:version` value. Write operations increment this version, invalidating old results without needing to manually remove each key.

## Configuration

Sensitive values are loaded from `.env` and should not be committed:

- Database passwords.
- PostgreSQL connection string.
- MongoDB connection string.
- Redis connection string.
- JWT secret key.

Non-sensitive values stay in `appsettings.json`:

- Selected database provider.
- MongoDB database and collection names.
- Redis cache flag and TTL.
- JWT issuer, audience, and expiration.

For the evaluation, create a `.env` file at the same level as the Docker Compose file with the following content:

```text
POSTGRES_PASSWORD=ev@luAt10n
POSTGRES_CONNECTION_STRING=Host=ambev.developerevaluation.database;Port=5432;Database=developer_evaluation;Username=developer;Password=ev@luAt10n

MONGO_ROOT_PASSWORD=ev@luAt10n
MONGO_CONNECTION_STRING=mongodb://developer:ev%40luAt10n@ambev.developerevaluation.nosql:27017

REDIS_PASSWORD=ev@luAt10n
REDIS_CONNECTION_STRING=ambev.developerevaluation.cache:6379,password=ev@luAt10n,abortConnect=false

JWT_SECRET_KEY=jJpaas+rtckRuEUVoccqQ1mRrB6Mm6kyxmz/DKTyoO1wApdZdf2qGjbT+PML1PgxzH49ti1P91rjhZ502brs2A==
```

Normally, I would put these values in Azure Key Vault together with the remaining configuration in `appsettings.json`.

## Run With Docker

```powershell
cd template/backend
docker compose up --build
```

Useful URLs:

- Swagger: `http://localhost:8080/swagger`
- Health check: `http://localhost:8080/health`

## Tests

Run all tests:

```powershell
cd template/backend
dotnet test Ambev.DeveloperEvaluation.sln --no-restore
```

Run by level:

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

Integration tests expect Docker services, or equivalent local services, to be available.

## Reviewer Notes

- Events currently log messages through `ILogger` using application-layer handlers, keeping the domain independent from infrastructure.
- Unit of Work centralizes `SaveChangesAsync` and transaction control for EF Core commands.
- The real `.env` file is intentionally ignored by Git.
- A NuGet warning may appear for `AutoMapper 13.0.1`; this version was kept because newer versions require a paid license.
- As future security improvements:
    - I would deactivate the user account after X failed login attempts.
    - I would add rate limiting to reduce brute-force attempts and API abuse.
    - I would configure security headers such as `strict-transport-security`, `x-content-type-options`, and `x-frame-options` at the hosting level.
    - I would evaluate replacing AutoMapper or implementing custom mappings with extension methods.
    - In a real-world scenario, I would not allow `CreateUserCommand` to receive `Role` directly through a public route. I would create a protected route to promote regular users to administrative roles.
