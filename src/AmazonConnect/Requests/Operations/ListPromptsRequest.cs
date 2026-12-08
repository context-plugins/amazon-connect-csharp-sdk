namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the ListPrompts operation.
/// </summary>
public sealed record ListPromptsRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response in the next request to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return per page. The default MaxResult size is 100.
    /// </summary>
    public int? MaxResults { get; init; }
}
