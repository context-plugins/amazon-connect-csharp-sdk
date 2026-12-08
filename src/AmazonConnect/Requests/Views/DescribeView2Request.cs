namespace AmazonConnect.Requests.Views;

/// <summary>
/// The inputs of the DescribeView2 operation.
/// </summary>
public sealed record DescribeView2Request
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instanceId in the ARN of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The ViewId of the view. This must be an ARN for Amazon Web Services managed views.
    /// </summary>
    public required string ViewId { get; init; }
}
