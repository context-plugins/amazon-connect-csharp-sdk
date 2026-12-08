using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchUserHierarchyGroups operation.
/// </summary>
public sealed record SearchUserHierarchyGroupsOperationRequest
{
    public SearchUserHierarchyGroupsRequest? Body { get; init; }
}
