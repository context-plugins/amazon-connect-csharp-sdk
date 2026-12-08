namespace AmazonConnect.Requests.IntegrationAssociations;

/// <summary>
/// The inputs of the DeleteIntegrationAssociation operation.
/// </summary>
public sealed record DeleteIntegrationAssociationRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier for the integration association.
    /// </summary>
    public required string IntegrationAssociationId { get; init; }
}
