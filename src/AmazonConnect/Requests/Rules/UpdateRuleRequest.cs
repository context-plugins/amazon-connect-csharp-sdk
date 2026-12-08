using AmazonConnect.Models;

namespace AmazonConnect.Requests.Rules;

/// <summary>
/// The inputs of the UpdateRule operation.
/// </summary>
public sealed record UpdateRuleRequest
{
    /// <summary>
    /// A unique identifier for the rule.
    /// </summary>
    public required string RuleId { get; init; }

    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public RulesRequestUpdateRule? Body { get; init; }
}
