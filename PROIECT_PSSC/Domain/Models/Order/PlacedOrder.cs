using System.Text;
namespace domain.models;

public record PlacedOrder(List<ValidatedOrderLine> OrderLines, ValidatedAddress DeliveryAddress, decimal TotalPrice, DateTime PlaceTime, int? OrderId) : IOrder
{
    public override string ToString()
    {
        StringBuilder stringBuilder = new();
        if (OrderId.HasValue)
        {
            stringBuilder.Append($"OrderId: {OrderId}");
        }
        stringBuilder.AppendLine($"PlaceTime: {PlaceTime.ToString()}");
        stringBuilder.AppendLine($"TotalPrice: {TotalPrice.ToString()}");
        stringBuilder.AppendLine($"DeliveryAddress: {DeliveryAddress.ToString()}");
        stringBuilder.AppendLine($"OrderLines: {{{string.Join("\n", OrderLines.Select(orderLine => orderLine.ToString()))}}}");
        return stringBuilder.ToString();
    }
}