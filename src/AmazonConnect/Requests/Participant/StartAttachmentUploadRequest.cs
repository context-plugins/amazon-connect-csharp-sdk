using AmazonConnect.Models;

namespace AmazonConnect.Requests.Participant;

/// <summary>
/// The inputs of the StartAttachmentUpload operation.
/// </summary>
public sealed record StartAttachmentUploadRequest
{
    /// <summary>
    /// The authentication token associated with the participant's connection.
    /// </summary>
    public required string XAmzBearer { get; init; }

    public ParticipantStartAttachmentUploadRequest? Body { get; init; }
}
