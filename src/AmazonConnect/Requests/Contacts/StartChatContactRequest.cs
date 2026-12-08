using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the StartChatContact operation.
/// </summary>
public sealed record StartChatContactRequest
{
    public ContactChatRequest? Body { get; init; }
}
