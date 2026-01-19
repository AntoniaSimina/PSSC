using domain.models;
namespace domain.operations;

public class ValidateAddressOperation
{
    public IAddress Validate(UnvalidatedAddress input)
    {
        if (string.IsNullOrWhiteSpace(input.Street) ||
            string.IsNullOrWhiteSpace(input.City) ||
            string.IsNullOrWhiteSpace(input.PostalCode))
        {
            return new InvalidatedAddress("Delivery address is incomplete.");
        }

        return new ValidatedAddress(input.Street, input.City, input.PostalCode);
    }
}