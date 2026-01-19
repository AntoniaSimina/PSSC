using domain.models;
namespace domain.workflowEvents;

public record ReceiptGenerationSucceededEvent(ProcessedReceipt receipt) : IBillingEvent;