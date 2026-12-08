using AmazonConnect.Models;

namespace AmazonConnect.Requests.Integrations;

/// <summary>
/// The inputs of the DeleteConnectInstanceIntegration operation.
/// </summary>
public sealed record DeleteConnectInstanceIntegrationRequest
{
    public required string ConnectInstanceId { get; init; }

    public V2ConnectInstanceIntegrationsDeleteRequest? Body { get; init; }
}
