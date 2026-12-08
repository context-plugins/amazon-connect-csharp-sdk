namespace AmazonConnect.Requests.Alias;

/// <summary>
/// The inputs of the DescribeContactFlowAlias operation.
/// </summary>
public sealed record DescribeContactFlowAliasRequest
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
    /// The identifier of the alias.
    /// </summary>
    public required string AliasId { get; init; }
}
