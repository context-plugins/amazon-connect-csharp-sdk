using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the SearchContacts operation.
/// </summary>
public sealed record SearchContactsOperationRequest
{
    public SearchContactsRequest? Body { get; init; }
}
