using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the CreateContact operation.
/// </summary>
public sealed record CreateContactRequest
{
    public ContactCreateContactRequest? Body { get; init; }
}
