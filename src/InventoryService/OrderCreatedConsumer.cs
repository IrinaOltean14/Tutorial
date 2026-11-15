using MassTransit;
using SharedContracts;

namespace InventoryService;

public sealed class OrderCreatedConsumer : IConsumer<OrderCreated>
{
    private readonly ILogger<OrderCreatedConsumer> _logger;

    public OrderCreatedConsumer(ILogger<OrderCreatedConsumer> logger)
    {
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderCreated> context)
    {
        var message = context.Message;

        _logger.LogInformation(
            "Processing Order #{OrderId}: reserving item '{Item}' for {User}",
            message.OrderId,
            message.Item,
            message.UserEmail);

        if (context.GetRetryAttempt() < 2)
        {
            _logger.LogWarning(
                "Simulated database timeout for Order #{OrderId} on attempt {Attempt}; retrying",
                message.OrderId,
                context.GetRetryAttempt() + 1);
            throw new InvalidOperationException("Database temporarily unavailable.");
        }

        await Task.Delay(TimeSpan.FromMilliseconds(200), context.CancellationToken);
        _logger.LogInformation(
            "Successfully completed processing for Order #{OrderId}",
            message.OrderId);
    }
}
