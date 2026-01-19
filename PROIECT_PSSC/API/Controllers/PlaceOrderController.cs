using Microsoft.AspNetCore.Mvc;
using domain.workflows;
using domain.workflowEvents;
using domain.models;
using domain.commands;
using events;
using DTO.events;
namespace API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PlaceOrderController : ControllerBase
{
    public PlaceOrderController(PlaceOrderWorkflow placeOrderWorkflow, IEventSender eventSender)
    {
        _placeOrderWorkflow = placeOrderWorkflow;
        _eventSender = eventSender;
    }

    [HttpPost]
    public async Task<IActionResult> PostPlaceOrder([FromBody] UnvalidatedOrder inputOrder)
    {
        IPlaceOrderEvent workflowResult = await _placeOrderWorkflow.ExecuteAsync(new PlaceOrderCommand(inputOrder));
        IActionResult response = workflowResult switch
        {
            PlaceOrderSuccessEvent @event => await PublishEvent(@event),
            PlaceOrderFailedEvent @event => BadRequest(@event.Reason),
            _ => throw new NotImplementedException()
        };
        return response;
    }

    private async Task<IActionResult> PublishEvent(PlaceOrderSuccessEvent successEvent)
    {
        await _eventSender.SendAsync(ORDERS_TOPIC, new OrderPlacedEvent(successEvent.order));
        return Ok();
    }

    private readonly PlaceOrderWorkflow _placeOrderWorkflow;
    private readonly IEventSender _eventSender;
    private const string ORDERS_TOPIC = "orders";
}
