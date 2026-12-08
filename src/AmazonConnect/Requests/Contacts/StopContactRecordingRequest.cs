using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the StopContactRecording operation.
/// </summary>
public sealed record StopContactRecordingRequest
{
    public ContactStopRecordingRequest? Body { get; init; }
}
