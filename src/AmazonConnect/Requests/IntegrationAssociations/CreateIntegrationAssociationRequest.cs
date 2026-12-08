using AmazonConnect.Models;

namespace AmazonConnect.Requests.IntegrationAssociations;

/// <summary>
/// The inputs of the CreateIntegrationAssociation operation.
/// </summary>
public sealed record CreateIntegrationAssociationRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public InstanceIntegrationAssociationsRequest? Body { get; init; }
}
