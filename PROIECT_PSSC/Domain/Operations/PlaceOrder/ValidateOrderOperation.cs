using domain.models;
namespace domain.operations;

public class ValidateOrderOperation : OrderOperation
{
    public ValidateOrderOperation(List<Product> products)
    {
        _products = products;
    }

    protected override IOrder OnUnvalidated(UnvalidatedOrder input)
    {
        var missingProducts = input.OrderLines
        .Select(orderLine => orderLine.ProductName)
        .Except(_products.Select(product => product.Name))
        .ToList();
        if (missingProducts.Any())
        {
            return new InvalidatedOrder($"The following products were not found: {string.Join(", ", missingProducts)}");
        }

        var validatedOrderLines = input.OrderLines
            .Zip(_products, (orderLine, product) => new ValidatedOrderLine(product, orderLine.Quantity))
            .ToList();
        if (validatedOrderLines.Any(orderLine => ((orderLine.Quantity > orderLine.OrderedProduct.Stock) || (orderLine.Quantity < LOWEST_QUANTITY_TO_ORDER))))
        {
            return new InvalidatedOrder("Tried to order an unavailable quantity.");
        }

        ValidateAddressOperation validateAddressOperation = new ValidateAddressOperation();
        IAddress address = validateAddressOperation.Validate(input.DeliveryAddress);
        return address switch
        {
            InvalidatedAddress invalidAddress => new InvalidatedOrder(invalidAddress.Reason),
            ValidatedAddress validAddress => new ValidatedOrder(validatedOrderLines, validAddress),
            _ => throw new NotImplementedException()
        };
    }

    private readonly List<Product> _products;
    private const int LOWEST_QUANTITY_TO_ORDER = 0;
    private const int NO_DIFFERENCE = 0;
}