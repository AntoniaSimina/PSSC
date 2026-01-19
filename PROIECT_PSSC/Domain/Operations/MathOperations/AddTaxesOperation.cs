using domain.models;
namespace domain.operations;

public class AddTaxesOperation : BillingOperation
{
    protected override IReceipt OnPending(PendingReceipt pendingReceipt)
    {
        decimal vatAmount = pendingReceipt.order.TotalPrice * VAT_RATE / 100;
        decimal commercialMarkupAmount = pendingReceipt.order.TotalPrice * COMMERCIAL_MARKUP_RATE / 100;
        return new TaxedReceipt(pendingReceipt.order.OrderLines, pendingReceipt.order.DeliveryAddress,
            pendingReceipt.order.TotalPrice + vatAmount + commercialMarkupAmount, pendingReceipt.order.OrderId!.Value);
    }

    private const decimal VAT_RATE = 19m;
    private const decimal COMMERCIAL_MARKUP_RATE = 5m;
}