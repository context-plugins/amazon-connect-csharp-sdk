using AmazonConnect.Models;

namespace AmazonConnect.Requests.Integrations;

/// <summary>
/// The inputs of the PutConnectInstanceIntegration operation.
/// </summary>
public sealed record PutConnectInstanceIntegrationRequest
{
    public required string ConnectInstanceId { get; init; }

    public V2ConnectInstanceIntegrationsRequest? Body { get; init; }
}
