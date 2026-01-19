using domain.models;
namespace domain.workflowEvents;

public static class ReceiptToEventConverter
{
    public static IBillingEvent ToEvent(this IReceipt receipt) => receipt switch
    {
        PendingReceipt => new ReceiptGenerationFailedEvent("Unexpected invalid state."),
        TaxedReceipt => new ReceiptGenerationFailedEvent("Unexpected invalid state."),
        ProcessedReceipt processedReceipt => new ReceiptGenerationSucceededEvent(processedReceipt),
        _ => throw new NotImplementedException(),
    };
}