using events;
using DTO.events;
using domain.workflows;
using domain.workflowEvents;
using domain.commands;
using domain.models;
namespace eventProcessors;

class OrderPlacedEventHandler : AbstractEventHandler<OrderPlacedEvent>
{
    public OrderPlacedEventHandler(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task<EventProcessingResult> OnHandleAsync(OrderPlacedEvent eventData)
    {
        using (var scope = _scopeFactory.CreateScope())
        {
            var billingWorkflow = scope.ServiceProvider.GetRequiredService<BillingWorkflow>();
            var shippingWorkflow = scope.ServiceProvider.GetRequiredService<ShippingWorkflow>();
            IBillingEvent billingResult = await billingWorkflow.ExecuteAsync(new GenerateReceiptCommand(new PendingReceipt(eventData.order)));
            IAWBEvent shippingResult = await shippingWorkflow.ExecuteAsync(new GenerateAWBCommand(new PendingAWB(eventData.order)));
            EventProcessingResult eventProcessingResult = (billingResult, shippingResult) switch
            {
                (ReceiptGenerationSucceededEvent, AWBGenerationSucceededEvent) => EventProcessingResult.Completed,
                (ReceiptGenerationFailedEvent, _) => EventProcessingResult.Failed,
                (_, AWBGenerationFailedEvent) => EventProcessingResult.Failed,
                _ => throw new NotImplementedException()
            };
            return eventProcessingResult;
        }
    }

    public override string[] EventTypes => new string[] { typeof(OrderPlacedEvent).Name };
    private readonly IServiceScopeFactory _scopeFactory;
}