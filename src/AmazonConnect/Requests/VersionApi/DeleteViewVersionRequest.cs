namespace AmazonConnect.Requests.VersionApi;

/// <summary>
/// The inputs of the DeleteViewVersion operation.
/// </summary>
public sealed record DeleteViewVersionRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instanceId in the ARN of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the view. Both ViewArn and ViewId can be used.
    /// </summary>
    public required string ViewId { get; init; }

    /// <summary>
    /// The version number of the view.
    /// </summary>
    public required int ViewVersion { get; init; }
}
