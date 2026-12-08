namespace AmazonConnect.Requests.EventStreams;

/// <summary>
/// The inputs of the DeleteEventStream operation.
/// </summary>
public sealed record DeleteEventStreamRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the event stream
    /// </summary>
    public required string EventStreamName { get; init; }
}
