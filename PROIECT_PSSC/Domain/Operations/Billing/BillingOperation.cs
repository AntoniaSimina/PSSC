using domain.models;
namespace domain.operations;

public abstract class BillingOperation : DomainOperation<IReceipt, IReceipt>
{
    public override IReceipt Transform(IReceipt receipt) => receipt switch
    {
        PendingReceipt pendingReceipt => OnPending(pendingReceipt),
        TaxedReceipt taxedReceipt => OnTaxed(taxedReceipt),
        _ => throw new NotImplementedException(),
    };

    protected virtual IReceipt OnPending(PendingReceipt pendingReceipt) => pendingReceipt;
    protected virtual IReceipt OnTaxed(TaxedReceipt taxedReceipt) => taxedReceipt;
}