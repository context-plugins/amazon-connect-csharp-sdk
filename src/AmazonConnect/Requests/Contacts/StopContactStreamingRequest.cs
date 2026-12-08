using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the StopContactStreaming operation.
/// </summary>
public sealed record StopContactStreamingRequest
{
    public ContactStopStreamingRequest? Body { get; init; }
}
