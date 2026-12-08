using AmazonConnect.Models;

namespace AmazonConnect.Requests.EventStreams;

/// <summary>
/// The inputs of the CreateEventStream operation.
/// </summary>
public sealed record CreateEventStreamRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the event stream.
    /// </summary>
    public required string EventStreamName { get; init; }

    public DomainsEventStreamsRequest? Body { get; init; }
}
