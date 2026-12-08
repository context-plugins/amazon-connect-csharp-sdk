using AmazonConnect.Models;

namespace AmazonConnect.Requests.AttachedFiles;

/// <summary>
/// The inputs of the BatchGetAttachedFileMetadata operation.
/// </summary>
public sealed record BatchGetAttachedFileMetadataRequest
{
    /// <summary>
    /// The unique identifier of the Connect instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The resource to which the attached file is (being) uploaded to. The supported resources are Cases, Email, and Task. This value must be a valid ARN.
    /// </summary>
    public required string AssociatedResourceArn { get; init; }

    public AttachedFilesRequest? Body { get; init; }
}
