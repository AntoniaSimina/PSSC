using domain.models;
namespace domain.workflowEvents;

public static class AWBToEventConverter
{
    public static IAWBEvent ToEvent(this IShipping shipping) => shipping switch
    {
        PendingAWB => new AWBGenerationFailedEvent("Unexpected invalid state."),
        GeneratedAWB generatedAWB => new AWBGenerationSucceededEvent(generatedAWB),
        _ => throw new NotImplementedException(),
    };
}