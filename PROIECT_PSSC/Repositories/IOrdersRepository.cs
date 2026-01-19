using domain.models;
namespace repositories;

public interface IOrdersRepository
{
    Task<PlacedOrder> AddOrderAsync(PlacedOrder order);
}