using AmazonConnect.Models;

namespace AmazonConnect.Requests.Association;

/// <summary>
/// The inputs of the UpdateDataIntegrationAssociation operation.
/// </summary>
public sealed record UpdateDataIntegrationAssociationRequest
{
    /// <summary>
    /// A unique identifier for the DataIntegration.
    /// </summary>
    public required string DataIntegrationIdentifier { get; init; }

    /// <summary>
    /// A unique identifier. of the DataIntegrationAssociation resource
    /// </summary>
    public required string DataIntegrationAssociationIdentifier { get; init; }

    public DataIntegrationsAssociationsRequestUpdateDataIntegrationAssociation? Body { get; init; }
}
