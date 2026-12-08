namespace AmazonConnect.Requests.AttachedFiles;

/// <summary>
/// The inputs of the CompleteAttachedFileUpload operation.
/// </summary>
public sealed record CompleteAttachedFileUploadRequest
{
    /// <summary>
    /// The unique identifier of the Connect Customer instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The unique identifier of the attached file resource.
    /// </summary>
    public required string FileId { get; init; }

    /// <summary>
    /// The resource to which the attached file is (being) uploaded to. The supported resources are Cases, Email, and Task. This value must be a valid ARN.
    /// </summary>
    public required string AssociatedResourceArn { get; init; }
}
