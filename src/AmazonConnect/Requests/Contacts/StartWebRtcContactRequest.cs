using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the StartWebRtcContact operation.
/// </summary>
public sealed record StartWebRtcContactRequest
{
    public ContactWebrtcRequest? Body { get; init; }
}
