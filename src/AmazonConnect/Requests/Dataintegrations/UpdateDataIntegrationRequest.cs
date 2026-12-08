using AmazonConnect.Models;

namespace AmazonConnect.Requests.Dataintegrations;

/// <summary>
/// The inputs of the UpdateDataIntegration operation.
/// </summary>
public sealed record UpdateDataIntegrationRequest
{
    /// <summary>
    /// A unique identifier for the DataIntegration.
    /// </summary>
    public required string Identifier { get; init; }

    public DataIntegrationsRequestUpdateDataIntegration? Body { get; init; }
}
