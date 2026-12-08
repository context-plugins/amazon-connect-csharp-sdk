using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the UpdateContactAttributes operation.
/// </summary>
public sealed record UpdateContactAttributesRequest
{
    public ContactAttributesRequest? Body { get; init; }
}
