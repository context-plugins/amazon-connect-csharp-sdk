using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the StartEmailContact operation.
/// </summary>
public sealed record StartEmailContactRequest
{
    public ContactEmailRequest? Body { get; init; }
}
