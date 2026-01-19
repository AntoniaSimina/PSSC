using repositories;
using DTO.contexts;
namespace DTO.repositories;

public class OrdersRepository : IOrdersRepository
{
    public OrdersRepository(StoreContext storeContext)
    {
        _storeContext = storeContext;
    }

    public async Task<domain.models.PlacedOrder> AddOrderAsync(domain.models.PlacedOrder order)
    {
        var orderHeader = new DTO.models.OrderHeader
        {
            Address = order.DeliveryAddress.ToString(),
            Total = order.TotalPrice,
            OrderingTime = order.PlaceTime,
            OrderLines = order.OrderLines.Select(
                orderLine => new DTO.models.OrderLine
                {
                    ProductId = orderLine.OrderedProduct.Id.Value,
                    Quantity = orderLine.Quantity
                }
            ).ToList()
        };
        _storeContext.OrderHeaders!.Add(orderHeader);
        await _storeContext.SaveChangesAsync();
        return order with { OrderId = orderHeader.OrderId };
    }

    private readonly StoreContext _storeContext;
}