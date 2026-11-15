namespace SharedContracts;

public sealed record OrderCreated(
    int OrderId,
    string Item,
    string UserEmail,
    DateTime CreatedAt);
