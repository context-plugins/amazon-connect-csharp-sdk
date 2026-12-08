namespace AmazonConnect.Requests.QuickConnects;

/// <summary>
/// The inputs of the DescribeQuickConnect operation.
/// </summary>
public sealed record DescribeQuickConnectRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier for the quick connect.
    /// </summary>
    public required string QuickConnectId { get; init; }
}
