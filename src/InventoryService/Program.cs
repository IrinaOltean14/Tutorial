using MassTransit;
using InventoryService;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<OrderCreatedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        var hostUri = new UriBuilder(
            "rabbitmq",
            builder.Configuration["RabbitMq:Host"] ?? "localhost")
        {
            Port = builder.Configuration.GetValue("RabbitMq:Port", 5673),
            Path = builder.Configuration["RabbitMq:VirtualHost"] ?? "/"
        }.Uri;

        cfg.Host(
            hostUri,
            host =>
            {
                host.Username(builder.Configuration["RabbitMq:Username"] ?? "guest");
                host.Password(builder.Configuration["RabbitMq:Password"] ?? "guest");
            });

        cfg.UseMessageRetry(retry =>
            retry.Interval(2, TimeSpan.FromSeconds(3)));
        cfg.ConfigureEndpoints(context);
    });
});

await builder.Build().RunAsync();
