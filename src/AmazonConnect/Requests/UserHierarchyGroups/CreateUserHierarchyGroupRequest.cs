using AmazonConnect.Models;

namespace AmazonConnect.Requests.UserHierarchyGroups;

/// <summary>
/// The inputs of the CreateUserHierarchyGroup operation.
/// </summary>
public sealed record CreateUserHierarchyGroupRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public UserHierarchyGroupsRequest? Body { get; init; }
}
