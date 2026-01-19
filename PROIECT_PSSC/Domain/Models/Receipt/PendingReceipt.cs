namespace domain.models;

public record PendingReceipt(PlacedOrder order) : IReceipt;