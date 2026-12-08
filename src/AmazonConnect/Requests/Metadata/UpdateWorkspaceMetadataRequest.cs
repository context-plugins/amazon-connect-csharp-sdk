using AmazonConnect.Models;

namespace AmazonConnect.Requests.Metadata;

/// <summary>
/// The inputs of the UpdateWorkspaceMetadata operation.
/// </summary>
public sealed record UpdateWorkspaceMetadataRequest
{
    /// <summary>
    /// The identifier of the Amazon Connect instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the workspace.
    /// </summary>
    public required string WorkspaceId { get; init; }

    public WorkspacesMetadataRequest? Body { get; init; }
}
