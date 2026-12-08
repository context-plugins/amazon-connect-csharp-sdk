using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the StartScreenSharing operation.
/// </summary>
public sealed record StartScreenSharingRequest
{
    public ContactScreenSharingRequest? Body { get; init; }
}
