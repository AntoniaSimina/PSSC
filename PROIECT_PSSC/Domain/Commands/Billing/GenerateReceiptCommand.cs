namespace domain.commands;
using domain.models;

public record GenerateReceiptCommand(PendingReceipt pendingReceipt);