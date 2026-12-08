using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the StartContactRecording operation.
/// </summary>
public sealed record StartContactRecordingRequest
{
    public ContactStartRecordingRequest? Body { get; init; }
}
