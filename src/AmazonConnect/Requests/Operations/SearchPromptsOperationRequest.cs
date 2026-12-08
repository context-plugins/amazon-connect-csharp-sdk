using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchPrompts operation.
/// </summary>
public sealed record SearchPromptsOperationRequest
{
    public SearchPromptsRequest? Body { get; init; }
}
