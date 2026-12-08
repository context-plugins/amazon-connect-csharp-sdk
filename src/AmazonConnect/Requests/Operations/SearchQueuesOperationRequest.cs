using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchQueues operation.
/// </summary>
public sealed record SearchQueuesOperationRequest
{
    public SearchQueuesRequest? Body { get; init; }
}
