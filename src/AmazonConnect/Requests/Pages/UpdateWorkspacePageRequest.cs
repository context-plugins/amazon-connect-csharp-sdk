using AmazonConnect.Models;

namespace AmazonConnect.Requests.Pages;

/// <summary>
/// The inputs of the UpdateWorkspacePage operation.
/// </summary>
public sealed record UpdateWorkspacePageRequest
{
    /// <summary>
    /// The identifier of the Amazon Connect instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the workspace.
    /// </summary>
    public required string WorkspaceId { get; init; }

    /// <summary>
    /// The current page identifier.
    /// </summary>
    public required string Page { get; init; }

    public WorkspacesPagesPageRequest? Body { get; init; }
}
