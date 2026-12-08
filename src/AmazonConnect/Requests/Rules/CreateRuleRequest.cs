using AmazonConnect.Models;

namespace AmazonConnect.Requests.Rules;

/// <summary>
/// The inputs of the CreateRule operation.
/// </summary>
public sealed record CreateRuleRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public RulesRequest? Body { get; init; }
}
