using DTO.events;

namespace domain.models;

public record PendingAWB(PlacedOrder order): IShipping;