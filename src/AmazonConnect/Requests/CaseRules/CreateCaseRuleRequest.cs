using AmazonConnect.Models;

namespace AmazonConnect.Requests.CaseRules;

/// <summary>
/// The inputs of the CreateCaseRule operation.
/// </summary>
public sealed record CreateCaseRuleRequest
{
    /// <summary>
    /// Unique identifier of a Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    public DomainsCaseRulesRequest? Body { get; init; }
}
