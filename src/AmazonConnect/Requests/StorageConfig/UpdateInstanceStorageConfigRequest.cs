using AmazonConnect.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.StorageConfig;

/// <summary>
/// The inputs of the UpdateInstanceStorageConfig operation.
/// </summary>
public sealed record UpdateInstanceStorageConfigRequest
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

    public InstanceStorageConfigRequestUpdateInstanceStorageConfig? Body { get; init; }
}
