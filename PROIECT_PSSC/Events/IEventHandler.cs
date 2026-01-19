using CloudNative.CloudEvents;
namespace events;

public interface IEventHandler
{
    string[] EventTypes { get; }
    Task<EventProcessingResult> HandleAsync(CloudEvent cloudEvent);
}