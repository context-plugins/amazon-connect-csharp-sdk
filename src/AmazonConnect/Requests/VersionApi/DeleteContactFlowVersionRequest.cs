namespace AmazonConnect.Requests.VersionApi;

/// <summary>
/// The inputs of the DeleteContactFlowVersion operation.
/// </summary>
public sealed record DeleteContactFlowVersionRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the flow.
    /// </summary>
    public required string ContactFlowId { get; init; }

    /// <summary>
    /// The identifier of the flow version.
    /// </summary>
    public required int ContactFlowVersion { get; init; }
}
