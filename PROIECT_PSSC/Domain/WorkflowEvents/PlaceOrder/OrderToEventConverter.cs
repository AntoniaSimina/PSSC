using domain.models;
namespace domain.workflowEvents;

public static class OrderToEventConverter
{
    public static IPlaceOrderEvent ToEvent(this IOrder order) => order switch
    {
        UnvalidatedOrder => new PlaceOrderFailedEvent("Unexpected invalid state."),
        ValidatedOrder => new PlaceOrderFailedEvent("Unexpected invalid state."),
        PaidOrder => new PlaceOrderFailedEvent("Unexpected invalid state."),
        InvalidatedOrder invalidOrder => new PlaceOrderFailedEvent(invalidOrder.Reason),
        PlacedOrder placedOrder => new PlaceOrderSuccessEvent(placedOrder),
        _ => throw new NotImplementedException(),
    };
}