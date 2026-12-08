using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchRules operation.
/// </summary>
public sealed record SearchRulesOperationRequest
{
    public SearchRulesRequest? Body { get; init; }
}
