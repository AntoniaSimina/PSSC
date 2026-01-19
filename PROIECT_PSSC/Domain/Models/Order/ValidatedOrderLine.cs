namespace domain.models;

public record ValidatedOrderLine(Product OrderedProduct, int Quantity)
{
    public override string ToString()
    {
        return $"ProductID: {OrderedProduct.Id}, Price: {OrderedProduct.Price}, OrderedQuantity: {Quantity}";
    }
}