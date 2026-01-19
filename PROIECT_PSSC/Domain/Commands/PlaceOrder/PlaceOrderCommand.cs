namespace domain.commands;
using domain.models;

public record PlaceOrderCommand(UnvalidatedOrder Order);