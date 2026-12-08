using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.StorageConfig;

/// <summary>
/// The inputs of the DisassociateInstanceStorageConfig operation.
/// </summary>
public sealed record DisassociateInstanceStorageConfigRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The existing association identifier that uniquely identifies the resource type and storage config for the given instance ID.
    /// </summary>
    public required string AssociationId { get; init; }

    /// <summary>
    /// A valid resource type.
    /// </summary>
    public required ResourceTypeVariantZypxlp ResourceType { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request. If not provided, the Amazon Web Services SDK populates this field. For more information about idempotency, see Making retries safe with idempotent APIs.
    /// </summary>
    public string? ClientToken { get; init; }
}
