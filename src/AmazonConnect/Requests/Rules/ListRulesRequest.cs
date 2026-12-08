using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.Rules;

/// <summary>
/// The inputs of the ListRules operation.
/// </summary>
public sealed record ListRulesRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The publish status of the rule.
    /// </summary>
    public PublishStatusListRules? PublishStatus { get; init; }

    /// <summary>
    /// The name of the event source.
    /// </summary>
    public EventSourceNameListRules? EventSourceName { get; init; }

    /// <summary>
    /// The maximum number of results to return per page.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response in the next request to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
