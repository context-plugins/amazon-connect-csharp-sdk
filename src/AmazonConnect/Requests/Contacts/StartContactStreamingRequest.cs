using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the StartContactStreaming operation.
/// </summary>
public sealed record StartContactStreamingRequest
{
    public ContactStartStreamingRequest? Body { get; init; }
}
