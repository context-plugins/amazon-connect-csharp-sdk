using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the StartContactMediaProcessing operation.
/// </summary>
public sealed record StartContactMediaProcessingRequest
{
    public ContactStartContactMediaProcessingRequest? Body { get; init; }
}
