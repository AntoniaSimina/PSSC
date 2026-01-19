namespace domain.workflowEvents;

public record ReceiptGenerationFailedEvent(string Reason) : IBillingEvent;