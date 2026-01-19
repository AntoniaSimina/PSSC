using domain.models;
namespace domain.operations;

public class AddBillingInformationsOperation : BillingOperation
{
    protected override IReceipt OnTaxed(TaxedReceipt taxedReceipt)
    {
        return new ProcessedReceipt(taxedReceipt.OrderLines, taxedReceipt.DeliveryAddress,
            taxedReceipt.PriceAfterTaxes, new CompanyDetails(), DateTime.Now, taxedReceipt.OrderId);
    }
}