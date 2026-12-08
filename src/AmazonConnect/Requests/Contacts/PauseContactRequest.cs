using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the PauseContact operation.
/// </summary>
public sealed record PauseContactRequest
{
    public ContactPauseRequest? Body { get; init; }
}
