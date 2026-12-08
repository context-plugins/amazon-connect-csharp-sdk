using AmazonConnect.Models;

namespace AmazonConnect.Requests.VersionApi;

/// <summary>
/// The inputs of the CreateViewVersion operation.
/// </summary>
public sealed record CreateViewVersionRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instanceId in the ARN of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the view. Both ViewArn and ViewId can be used.
    /// </summary>
    public required string ViewId { get; init; }

    public ViewsVersionsRequest? Body { get; init; }
}
