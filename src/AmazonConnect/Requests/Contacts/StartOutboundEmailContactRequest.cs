using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the StartOutboundEmailContact operation.
/// </summary>
public sealed record StartOutboundEmailContactRequest
{
    public ContactOutboundEmailRequest? Body { get; init; }
}
