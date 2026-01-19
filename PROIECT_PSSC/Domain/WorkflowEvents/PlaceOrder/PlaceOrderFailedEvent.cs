namespace domain.workflowEvents;

public record PlaceOrderFailedEvent(string Reason) : IPlaceOrderEvent;