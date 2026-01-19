namespace domain.models;

public record ValidatedOrder(List<ValidatedOrderLine> OrderLines, ValidatedAddress DeliveryAddress) : IOrder;