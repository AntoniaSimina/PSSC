using domain.commands;
using domain.workflowEvents;
using domain.models;
using domain.operations;
using repositories;
namespace domain.workflows;

public class PlaceOrderWorkflow
{
    public PlaceOrderWorkflow(IProductsRepository productsRepository, IOrdersRepository ordersRepository)
    {
        _productsRepository = productsRepository;
        _ordersRepository = ordersRepository;
    }

    public async Task<IPlaceOrderEvent> ExecuteAsync(PlaceOrderCommand command)
    {
        List<Product> orderedProducts = new List<Product>();
        foreach (var orderLine in command.Order.OrderLines)
        {
            Product? orderedProduct = await _productsRepository.GetProductAsync(orderLine.ProductName);
            if (orderedProduct == null)
            {
                continue;
            }
            orderedProducts.Add(orderedProduct);
        }

        IOrder order = new ValidateOrderOperation(orderedProducts).Transform(command.Order);
        order = new PayOrderOperation().Transform(order);
        order = new PlaceOrderOperation().Transform(order);
        if (order is PlacedOrder placedOrder)
        {
            await _productsRepository.UpdateProductsAsync(placedOrder.OrderLines.Select(orderLine => orderLine.OrderedProduct).ToList());
            order = await _ordersRepository.AddOrderAsync(placedOrder);
        }

        return order.ToEvent();
    }

    private readonly IProductsRepository _productsRepository;
    private readonly IOrdersRepository _ordersRepository;
}