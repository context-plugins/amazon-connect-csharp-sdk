using AmazonConnect.Models;

namespace AmazonConnect.Requests.EventTriggers;

/// <summary>
/// The inputs of the UpdateEventTrigger operation.
/// </summary>
public sealed record UpdateEventTriggerRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique name of the event trigger.
    /// </summary>
    public required string EventTriggerName { get; init; }

    public DomainsEventTriggersRequestUpdateEventTrigger? Body { get; init; }
}
