using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchQuickConnects operation.
/// </summary>
public sealed record SearchQuickConnectsOperationRequest
{
    public SearchQuickConnectsRequest? Body { get; init; }
}
