namespace domain.models;

public record PaidOrder(List<ValidatedOrderLine> OrderLines, ValidatedAddress DeliveryAddress, decimal TotalPrice) : IOrder;