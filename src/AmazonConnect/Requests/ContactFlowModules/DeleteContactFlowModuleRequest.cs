namespace AmazonConnect.Requests.ContactFlowModules;

/// <summary>
/// The inputs of the DeleteContactFlowModule operation.
/// </summary>
public sealed record DeleteContactFlowModuleRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the flow module.
    /// </summary>
    public required string ContactFlowModuleId { get; init; }
}
