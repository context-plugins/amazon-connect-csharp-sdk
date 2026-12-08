using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the ResumeContactRecording operation.
/// </summary>
public sealed record ResumeContactRecordingRequest
{
    public ContactResumeRecordingRequest? Body { get; init; }
}
