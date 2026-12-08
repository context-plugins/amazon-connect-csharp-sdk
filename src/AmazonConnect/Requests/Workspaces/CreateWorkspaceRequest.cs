using AmazonConnect.Models;

namespace AmazonConnect.Requests.Workspaces;

/// <summary>
/// The inputs of the CreateWorkspace operation.
/// </summary>
public sealed record CreateWorkspaceRequest
{
    /// <summary>
    /// The identifier of the Amazon Connect instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public WorkspacesRequest? Body { get; init; }
}
