using domain.models;
namespace domain.operations;

public abstract class ShippingOperation : DomainOperation<IShipping, IShipping>
{
    public override IShipping Transform(IShipping shipping) => shipping switch
    {
        PendingAWB pendingAWB => OnPending(pendingAWB),
        _ => throw new NotImplementedException(),
    };

    protected virtual IShipping OnPending(PendingAWB pendingAWB) => pendingAWB;
}