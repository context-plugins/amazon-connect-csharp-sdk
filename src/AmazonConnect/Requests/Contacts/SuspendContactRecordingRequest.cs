using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the SuspendContactRecording operation.
/// </summary>
public sealed record SuspendContactRecordingRequest
{
    public ContactSuspendRecordingRequest? Body { get; init; }
}
