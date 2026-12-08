using AmazonConnect.Models;

namespace AmazonConnect.Requests.Participant;

/// <summary>
/// The inputs of the CompleteAttachmentUpload operation.
/// </summary>
public sealed record CompleteAttachmentUploadRequest
{
    /// <summary>
    /// The authentication token associated with the participant's connection.
    /// </summary>
    public required string XAmzBearer { get; init; }

    public ParticipantCompleteAttachmentUploadRequest? Body { get; init; }
}
