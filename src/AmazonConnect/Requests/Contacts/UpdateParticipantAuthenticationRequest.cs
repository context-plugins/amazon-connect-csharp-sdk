using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the UpdateParticipantAuthentication operation.
/// </summary>
public sealed record UpdateParticipantAuthenticationRequest
{
    public ContactUpdateParticipantAuthenticationRequest? Body { get; init; }
}
