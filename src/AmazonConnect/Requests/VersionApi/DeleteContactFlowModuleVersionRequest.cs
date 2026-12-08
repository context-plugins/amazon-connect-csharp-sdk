namespace AmazonConnect.Requests.VersionApi;

/// <summary>
/// The inputs of the DeleteContactFlowModuleVersion operation.
/// </summary>
public sealed record DeleteContactFlowModuleVersionRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the flow module.
    /// </summary>
    public required string ContactFlowModuleId { get; init; }

    /// <summary>
    /// The version of the flow module to delete.
    /// </summary>
    public required int ContactFlowModuleVersion { get; init; }
}
