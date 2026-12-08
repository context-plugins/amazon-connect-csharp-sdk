namespace AmazonConnect.Requests.UseCases;

/// <summary>
/// The inputs of the DeleteUseCase operation.
/// </summary>
public sealed record DeleteUseCaseRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier for the integration association.
    /// </summary>
    public required string IntegrationAssociationId { get; init; }

    /// <summary>
    /// The identifier for the use case.
    /// </summary>
    public required string UseCaseId { get; init; }
}
