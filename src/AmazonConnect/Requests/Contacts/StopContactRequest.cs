using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the StopContact operation.
/// </summary>
public sealed record StopContactRequest
{
    public ContactStopRequest? Body { get; init; }
}
