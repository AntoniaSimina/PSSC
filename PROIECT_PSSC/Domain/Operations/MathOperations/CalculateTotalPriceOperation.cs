using domain.models;
namespace domain.operations;

public class CalculateTotalPriceOperation
{
    public CalculateTotalPriceOperation(List<ValidatedOrderLine> orderLines)
    {
        _orderLines = orderLines;
    }

    public decimal Exec()
    {
        return _orderLines.Sum(orderLine => orderLine.OrderedProduct.Price * orderLine.Quantity);
    }

    private readonly List<ValidatedOrderLine> _orderLines;
}