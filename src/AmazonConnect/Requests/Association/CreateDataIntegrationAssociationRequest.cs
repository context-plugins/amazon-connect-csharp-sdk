using AmazonConnect.Models;

namespace AmazonConnect.Requests.Association;

/// <summary>
/// The inputs of the CreateDataIntegrationAssociation operation.
/// </summary>
public sealed record CreateDataIntegrationAssociationRequest
{
    /// <summary>
    /// A unique identifier for the DataIntegration.
    /// </summary>
    public required string DataIntegrationIdentifier { get; init; }

    public DataIntegrationsAssociationsRequest? Body { get; init; }
}
