using AmazonConnect.Models;

namespace AmazonConnect.Requests.Eventintegrations;

/// <summary>
/// The inputs of the CreateEventIntegration operation.
/// </summary>
public sealed record CreateEventIntegrationRequest
{
    public EventIntegrationsRequest? Body { get; init; }
}
