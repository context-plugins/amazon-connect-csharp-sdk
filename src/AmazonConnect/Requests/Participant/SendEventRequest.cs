using AmazonConnect.Models;

namespace AmazonConnect.Requests.Participant;

/// <summary>
/// The inputs of the SendEvent operation.
/// </summary>
public sealed record SendEventRequest
{
    /// <summary>
    /// The authentication token associated with the participant's connection.
    /// </summary>
    public required string XAmzBearer { get; init; }

    public ParticipantEventRequest? Body { get; init; }
}
