namespace domain.models;

public record TaxedReceipt(List<ValidatedOrderLine> OrderLines, ValidatedAddress DeliveryAddress, decimal PriceAfterTaxes, int OrderId) : IReceipt;