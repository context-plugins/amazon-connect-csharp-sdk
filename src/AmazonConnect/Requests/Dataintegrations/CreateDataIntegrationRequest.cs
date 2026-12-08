using AmazonConnect.Models;

namespace AmazonConnect.Requests.Dataintegrations;

/// <summary>
/// The inputs of the CreateDataIntegration operation.
/// </summary>
public sealed record CreateDataIntegrationRequest
{
    public DataIntegrationsRequest? Body { get; init; }
}
