namespace AmazonConnect.Requests.UserHierarchyGroups;

/// <summary>
/// The inputs of the DescribeUserHierarchyGroup operation.
/// </summary>
public sealed record DescribeUserHierarchyGroupRequest
{
    /// <summary>
    /// The identifier of the hierarchy group.
    /// </summary>
    public required string HierarchyGroupId { get; init; }

    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }
}
