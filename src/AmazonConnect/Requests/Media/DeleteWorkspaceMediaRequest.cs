using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.Media;

/// <summary>
/// The inputs of the DeleteWorkspaceMedia operation.
/// </summary>
public sealed record DeleteWorkspaceMediaRequest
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
    /// The type of media to delete. Valid values are: IMAGE_LOGO_FAVICON and IMAGE_LOGO_HORIZONTAL.
    /// </summary>
    public required MediaType MediaType { get; init; }
}
