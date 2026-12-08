using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.AttachedFiles;

/// <summary>
/// The inputs of the GetAttachedFile operation.
/// </summary>
public sealed record GetAttachedFileRequest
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

    /// <summary>
    /// Optional override for the expiry of the pre-signed S3 URL in seconds. The default value is 300.
    /// </summary>
    public int? UrlExpiryInSeconds { get; init; }

    /// <summary>
    /// Specifies how a browser handles the file at the pre-signed URL. The valid values are the following: INLINE Displays the file in the browser. ATTACHMENT Downloads the file. This is the default.
    /// </summary>
    public UrlContentDisposition? UrlContentDisposition { get; init; }
}
