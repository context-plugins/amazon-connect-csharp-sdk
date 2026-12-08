using AmazonConnect.Models;

namespace AmazonConnect.Requests.Participant;

/// <summary>
/// The inputs of the GetTranscript operation.
/// </summary>
public sealed record GetTranscriptRequest
{
    /// <summary>
    /// The authentication token associated with the participant's connection.
    /// </summary>
    public required string XAmzBearer { get; init; }

    public ParticipantTranscriptRequest? Body { get; init; }
}
