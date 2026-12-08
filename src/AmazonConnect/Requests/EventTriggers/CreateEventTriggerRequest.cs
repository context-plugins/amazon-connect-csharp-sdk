using AmazonConnect.Models;

namespace AmazonConnect.Requests.EventTriggers;

/// <summary>
/// The inputs of the CreateEventTrigger operation.
/// </summary>
public sealed record CreateEventTriggerRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique name of the event trigger.
    /// </summary>
    public required string EventTriggerName { get; init; }

    public DomainsEventTriggersRequest? Body { get; init; }
}
