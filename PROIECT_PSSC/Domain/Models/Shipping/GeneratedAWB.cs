namespace domain.models;

public record GeneratedAWB(DateTime IssuedDate, int OrderId, string AwbValue): IShipping;