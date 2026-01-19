using domain.models;
namespace domain.operations;

public abstract class OrderOperation : DomainOperation<IOrder, IOrder>
{
    public override IOrder Transform(IOrder order) => order switch
    {
        UnvalidatedOrder unvalidatedOrder => OnUnvalidated(unvalidatedOrder),
        ValidatedOrder validatedOrder => OnValidated(validatedOrder),
        InvalidatedOrder invalidatedOrder => OnInvalidated(invalidatedOrder),
        PaidOrder paidOrder => OnPaidOrder(paidOrder),
        _ => throw new NotImplementedException(),
    };

    protected virtual IOrder OnUnvalidated(UnvalidatedOrder unvalidatedOrder) => unvalidatedOrder;
    protected virtual IOrder OnInvalidated(InvalidatedOrder invalidatedOrder) => invalidatedOrder;
    protected virtual IOrder OnValidated(ValidatedOrder validatedOrder) => validatedOrder;
    protected virtual IOrder OnPaidOrder(PaidOrder paidOrder) => paidOrder;
}