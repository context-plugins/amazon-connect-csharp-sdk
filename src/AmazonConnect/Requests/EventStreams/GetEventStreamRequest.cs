namespace AmazonConnect.Requests.EventStreams;

/// <summary>
/// The inputs of the GetEventStream operation.
/// </summary>
public sealed record GetEventStreamRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the event stream provided during create operations.
    /// </summary>
    public required string EventStreamName { get; init; }
}
