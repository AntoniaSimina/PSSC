namespace domain.models;

public record ProcessedReceipt(List<ValidatedOrderLine> OrderLines, ValidatedAddress DeliveryAddress,
    decimal TotalPrice, CompanyDetails IssuerDetails, DateTime IssuedDate, int OrderId) : IReceipt;