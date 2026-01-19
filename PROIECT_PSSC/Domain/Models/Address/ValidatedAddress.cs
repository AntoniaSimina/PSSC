namespace domain.models;

public record ValidatedAddress(string Street, string City, string PostalCode) : IAddress
{
    public override string ToString()
    {
        return $"{Street}, {City}, {PostalCode}";
    }
}