namespace AmazonConnect.Requests.CaseRules;

/// <summary>
/// The inputs of the DeleteCaseRule operation.
/// </summary>
public sealed record DeleteCaseRuleRequest
{
    /// <summary>
    /// Unique identifier of a Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    /// <summary>
    /// Unique identifier of a case rule.
    /// </summary>
    public required string CaseRuleId { get; init; }
}
