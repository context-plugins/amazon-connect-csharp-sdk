using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the CreateAttachedFile operation.
/// </summary>
public sealed record CreateAttachedFileRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The ARN of the completed voice contact to attach the file to. Only voice contacts with Telephony subtype are supported. This value must be a valid ARN.
    /// </summary>
    public required string AssociatedResourceArn { get; init; }

    public AttachedFilesFilesRequest? Body { get; init; }
}
