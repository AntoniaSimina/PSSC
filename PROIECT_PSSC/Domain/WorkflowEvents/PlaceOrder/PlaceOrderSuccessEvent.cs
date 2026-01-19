using domain.models;
namespace domain.workflowEvents;

public record PlaceOrderSuccessEvent(PlacedOrder order) : IPlaceOrderEvent;