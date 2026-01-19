using domain.models;
namespace domain.operations;

public class PayOrderOperation : OrderOperation
{
    public PayOrderOperation() {}

    protected override IOrder OnValidated(ValidatedOrder input)
    {
        CalculateTotalPriceOperation calculateTotalPriceOperation = new CalculateTotalPriceOperation(input.OrderLines);

        if (!wasPaymentSucessful())
        {
            return new InvalidatedOrder("Payment failed.");
        }
        var updatedOrderLines = input.OrderLines
            .Select(orderLine =>
            {
                var updatedProduct = orderLine.OrderedProduct with
                {
                    Stock = orderLine.OrderedProduct.Stock - orderLine.Quantity
                };
                return new ValidatedOrderLine(updatedProduct, orderLine.Quantity);
            }).ToList();
        return new PaidOrder(
                updatedOrderLines,
                input.DeliveryAddress,
                calculateTotalPriceOperation.Exec()
            );
    }

    private bool wasPaymentSucessful()
    {
        return random.Next(LOWER_LIMIT, UPPER_LIMIT) < THRESHOLD;
    }

    private static readonly Random random = new Random();
    private const int THRESHOLD = 80;
    private const int LOWER_LIMIT = 1;
    private const int UPPER_LIMIT = 101;
}