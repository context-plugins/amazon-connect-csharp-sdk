namespace AmazonConnect.Requests.EventTriggers;

/// <summary>
/// The inputs of the DeleteEventTrigger operation.
/// </summary>
public sealed record DeleteEventTriggerRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique name of the event trigger.
    /// </summary>
    public required string EventTriggerName { get; init; }
}
