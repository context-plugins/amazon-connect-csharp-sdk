using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the StartTaskContact operation.
/// </summary>
public sealed record StartTaskContactRequest
{
    public ContactTaskRequest? Body { get; init; }
}
