using domain.models;
namespace domain.workflowEvents;

public record AWBGenerationSucceededEvent(GeneratedAWB AWB) : IAWBEvent;