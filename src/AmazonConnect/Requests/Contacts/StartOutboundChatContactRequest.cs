using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the StartOutboundChatContact operation.
/// </summary>
public sealed record StartOutboundChatContactRequest
{
    public ContactOutboundChatRequest? Body { get; init; }
}
