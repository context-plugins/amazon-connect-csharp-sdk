namespace AmazonConnect.Requests.Rules;

/// <summary>
/// The inputs of the DeleteRule operation.
/// </summary>
public sealed record DeleteRuleRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// A unique identifier for the rule.
    /// </summary>
    public required string RuleId { get; init; }
}
