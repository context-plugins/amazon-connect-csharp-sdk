using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the CreateParticipant operation.
/// </summary>
public sealed record CreateParticipantRequest
{
    public ContactCreateParticipantRequest? Body { get; init; }
}
