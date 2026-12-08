namespace AmazonConnect.Requests.Eventintegrations;

/// <summary>
/// The inputs of the GetEventIntegration operation.
/// </summary>
public sealed record GetEventIntegrationRequest
{
    /// <summary>
    /// The name of the event integration.
    /// </summary>
    public required string Name { get; init; }
}
