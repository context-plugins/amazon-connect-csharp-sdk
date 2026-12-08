using AmazonConnect.Models;

namespace AmazonConnect.Requests.Participant;

/// <summary>
/// The inputs of the GetAuthenticationUrl operation.
/// </summary>
public sealed record GetAuthenticationUrlRequest
{
    /// <summary>
    /// The authentication token associated with the participant's connection.
    /// </summary>
    public required string XAmzBearer { get; init; }

    public ParticipantAuthenticationUrlRequest? Body { get; init; }
}
