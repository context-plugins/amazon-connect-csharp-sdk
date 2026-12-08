using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the StartAssistantContact operation.
/// </summary>
public sealed record StartAssistantContactRequest
{
    public ContactAssistantRequest? Body { get; init; }
}
