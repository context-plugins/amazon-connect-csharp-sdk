using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the StartOutboundVoiceContact operation.
/// </summary>
public sealed record StartOutboundVoiceContactRequest
{
    public ContactOutboundVoiceRequest? Body { get; init; }
}
