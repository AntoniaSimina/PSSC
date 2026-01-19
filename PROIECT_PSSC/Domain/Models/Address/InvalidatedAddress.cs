namespace domain.models;

public record InvalidatedAddress(string Reason) : IAddress;