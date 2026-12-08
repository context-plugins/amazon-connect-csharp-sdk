using AmazonConnect.Models;

namespace AmazonConnect.Requests.Metadata;

/// <summary>
/// The inputs of the UpdateViewMetadata operation.
/// </summary>
public sealed record UpdateViewMetadataRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instanceId in the ARN of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the view. Both ViewArn and ViewId can be used.
    /// </summary>
    public required string ViewId { get; init; }

    public ViewsMetadataRequest? Body { get; init; }
}
