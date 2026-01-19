namespace domain.models;

public record UnvalidatedOrder(List<UnvalidatedOrderLine> OrderLines, UnvalidatedAddress DeliveryAddress) : IOrder; //to do: make OrderLines a SET (avoid redundancy)