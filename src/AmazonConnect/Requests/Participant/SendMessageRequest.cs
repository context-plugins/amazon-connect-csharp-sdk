using AmazonConnect.Models;

namespace AmazonConnect.Requests.Participant;

/// <summary>
/// The inputs of the SendMessage operation.
/// </summary>
public sealed record SendMessageRequest
{
    /// <summary>
    /// The authentication token associated with the connection.
    /// </summary>
    public required string XAmzBearer { get; init; }

    public ParticipantMessageRequest? Body { get; init; }
}
