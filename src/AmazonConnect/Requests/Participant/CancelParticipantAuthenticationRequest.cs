using AmazonConnect.Models;

namespace AmazonConnect.Requests.Participant;

/// <summary>
/// The inputs of the CancelParticipantAuthentication operation.
/// </summary>
public sealed record CancelParticipantAuthenticationRequest
{
    /// <summary>
    /// The authentication token associated with the participant's connection.
    /// </summary>
    public required string XAmzBearer { get; init; }

    public ParticipantCancelAuthenticationRequest? Body { get; init; }
}
