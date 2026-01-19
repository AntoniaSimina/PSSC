namespace domain.workflowEvents;

public record AWBGenerationFailedEvent(string Reason) : IAWBEvent;