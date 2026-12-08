using AmazonConnect.Models;

namespace AmazonConnect.Requests.Eventintegrations;

/// <summary>
/// The inputs of the UpdateEventIntegration operation.
/// </summary>
public sealed record UpdateEventIntegrationRequest
{
    /// <summary>
    /// The name of the event integration.
    /// </summary>
    public required string Name { get; init; }

    public EventIntegrationsRequestUpdateEventIntegration? Body { get; init; }
}
