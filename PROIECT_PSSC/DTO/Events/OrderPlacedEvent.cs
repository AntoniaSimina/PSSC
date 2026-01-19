using domain.models;
namespace DTO.events;

public record OrderPlacedEvent(PlacedOrder order)
{
    public override string ToString()
    {
        return order.ToString();
    }
}