namespace domain.models;

public record InvalidatedOrder(string Reason) : IOrder;