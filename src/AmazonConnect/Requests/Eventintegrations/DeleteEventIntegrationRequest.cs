namespace AmazonConnect.Requests.Eventintegrations;

/// <summary>
/// The inputs of the DeleteEventIntegration operation.
/// </summary>
public sealed record DeleteEventIntegrationRequest
{
    /// <summary>
    /// The name of the event integration.
    /// </summary>
    public required string Name { get; init; }
}
