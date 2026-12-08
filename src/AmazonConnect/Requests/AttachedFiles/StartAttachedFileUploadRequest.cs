using AmazonConnect.Models;

namespace AmazonConnect.Requests.AttachedFiles;

/// <summary>
/// The inputs of the StartAttachedFileUpload operation.
/// </summary>
public sealed record StartAttachedFileUploadRequest
{
    /// <summary>
    /// The unique identifier of the Connect Customer instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The resource to which the attached file is (being) uploaded to. The supported resources are Cases, Email, and Task. This value must be a valid ARN.
    /// </summary>
    public required string AssociatedResourceArn { get; init; }

    public AttachedFilesRequestStartAttachedFileUpload? Body { get; init; }
}
