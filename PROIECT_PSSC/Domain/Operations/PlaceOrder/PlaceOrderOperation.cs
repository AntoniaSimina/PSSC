using domain.models;
namespace domain.operations;

public class PlaceOrderOperation : OrderOperation
{
    public PlaceOrderOperation() {}

    protected override IOrder OnPaidOrder(PaidOrder input)
    {
        return new PlacedOrder(input.OrderLines, input.DeliveryAddress, input.TotalPrice, DateTime.Now, null);
    }
}