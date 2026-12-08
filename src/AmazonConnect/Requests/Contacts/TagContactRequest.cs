using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the TagContact operation.
/// </summary>
public sealed record TagContactRequest
{
    public ContactTagsRequest? Body { get; init; }
}
