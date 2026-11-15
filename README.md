# Event-driven orders with .NET 8 and RabbitMQ

This solution demonstrates asynchronous order-event publishing with MassTransit.
`OrderService` publishes an immutable `OrderCreated` event, and `InventoryService`
consumes it from a RabbitMQ queue. The consumer deliberately fails twice; MassTransit
retries twice at three-second intervals and the third processing attempt succeeds.
Messages that still fail after retries are moved to MassTransit's generated `_error`
queue.

## Requirements

- .NET 8 SDK
- Docker with Docker Compose

## Run locally

Start RabbitMQ from the solution root:

```powershell
docker compose up -d
```

The management dashboard is at <http://localhost:15672> (`guest` / `guest`).
These default credentials are for this local tutorial only.

In one terminal, start the consumer:

```powershell
dotnet run --project src/InventoryService/InventoryService.csproj
```

In another terminal, start the API:

```powershell
dotnet run --project src/OrderService/OrderService.csproj
```

Publish an order event (no request body is required):

```powershell
curl -X POST http://localhost:5272/orders
```

The API responds after publishing, while the worker logs the two retry failures
and then successful processing.

RabbitMQ connection settings can be overridden with the standard .NET
configuration environment variables, for example `RabbitMq__Host`,
`RabbitMq__Username`, and `RabbitMq__Password`.
