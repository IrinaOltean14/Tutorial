using MassTransit;
using SharedContracts;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((_, cfg) =>
    {
        cfg.Host(
            builder.Configuration["RabbitMq:Host"] ?? "localhost",
            builder.Configuration["RabbitMq:VirtualHost"] ?? "/",
            host =>
            {
                host.Username(builder.Configuration["RabbitMq:Username"] ?? "guest");
                host.Password(builder.Configuration["RabbitMq:Password"] ?? "guest");
            });
    });
});

var app = builder.Build();

app.MapPost("/orders", async (IPublishEndpoint publishEndpoint) =>
{
    var orderId = Random.Shared.Next(1000, 10_000);
    var orderCreated = new OrderCreated(
        orderId,
        "Mechanical Keyboard",
        "alice@example.com",
        DateTime.UtcNow);

    await publishEndpoint.Publish(orderCreated);

    return Results.Ok(new
    {
        Message = $"Order #{orderId} placed successfully and event published!",
        OrderId = orderId
    });
});

app.Run();
