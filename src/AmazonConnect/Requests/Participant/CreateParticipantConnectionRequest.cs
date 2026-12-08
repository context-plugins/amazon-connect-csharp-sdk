using AmazonConnect.Models;

namespace AmazonConnect.Requests.Participant;

/// <summary>
/// The inputs of the CreateParticipantConnection operation.
/// </summary>
public sealed record CreateParticipantConnectionRequest
{
    /// <summary>
    /// This is a header parameter. The ParticipantToken as obtained from StartChatContact API response.
    /// </summary>
    public required string XAmzBearer { get; init; }

    public ParticipantConnectionRequest? Body { get; init; }
}
