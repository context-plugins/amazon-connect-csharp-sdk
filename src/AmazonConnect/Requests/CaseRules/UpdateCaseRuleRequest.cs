using AmazonConnect.Models;

namespace AmazonConnect.Requests.CaseRules;

/// <summary>
/// The inputs of the UpdateCaseRule operation.
/// </summary>
public sealed record UpdateCaseRuleRequest
{
    /// <summary>
    /// Unique identifier of a Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    /// <summary>
    /// Unique identifier of a case rule.
    /// </summary>
    public required string CaseRuleId { get; init; }

    public DomainsCaseRulesRequestUpdateCaseRule? Body { get; init; }
}
