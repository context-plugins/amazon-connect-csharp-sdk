using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the StopContactMediaProcessing operation.
/// </summary>
public sealed record StopContactMediaProcessingRequest
{
    public ContactStopContactMediaProcessingRequest? Body { get; init; }
}
