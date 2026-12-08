namespace AmazonConnect.Requests.Instances;

/// <summary>
/// The inputs of the DescribeInstance operation.
/// </summary>
public sealed record DescribeInstanceRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }
}
