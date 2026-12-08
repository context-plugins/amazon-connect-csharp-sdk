using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetCaseRule operation.
/// </summary>
public sealed record BatchGetCaseRuleRequest
{
    /// <summary>
    /// Unique identifier of a Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    public DomainsRulesBatchRequest? Body { get; init; }
}
