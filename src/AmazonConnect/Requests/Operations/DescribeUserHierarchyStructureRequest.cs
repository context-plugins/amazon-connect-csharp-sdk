namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the DescribeUserHierarchyStructure operation.
/// </summary>
public sealed record DescribeUserHierarchyStructureRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }
}
