using AmazonConnect.Models;

namespace AmazonConnect.Requests.Media;

/// <summary>
/// The inputs of the ImportWorkspaceMedia operation.
/// </summary>
public sealed record ImportWorkspaceMediaRequest
{
    /// <summary>
    /// The identifier of the Amazon Connect instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the workspace.
    /// </summary>
    public required string WorkspaceId { get; init; }

    public WorkspacesMediaRequest? Body { get; init; }
}
