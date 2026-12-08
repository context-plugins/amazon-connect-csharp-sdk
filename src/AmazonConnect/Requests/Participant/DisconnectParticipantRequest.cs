using AmazonConnect.Models;

namespace AmazonConnect.Requests.Participant;

/// <summary>
/// The inputs of the DisconnectParticipant operation.
/// </summary>
public sealed record DisconnectParticipantRequest
{
    /// <summary>
    /// The authentication token associated with the participant's connection.
    /// </summary>
    public required string XAmzBearer { get; init; }

    public ParticipantDisconnectRequest? Body { get; init; }
}
