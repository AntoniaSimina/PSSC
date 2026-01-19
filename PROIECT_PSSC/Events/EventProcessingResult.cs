namespace events;

public enum EventProcessingResult
{
    Completed,
    Retry,
    Failed
}