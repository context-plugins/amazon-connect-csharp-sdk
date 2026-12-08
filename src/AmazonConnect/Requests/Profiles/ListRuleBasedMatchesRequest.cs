namespace AmazonConnect.Requests.Profiles;

/// <summary>
/// The inputs of the ListRuleBasedMatches operation.
/// </summary>
public sealed record ListRuleBasedMatchesRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The pagination token from the previous ListRuleBasedMatches API call.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of MatchIds returned per page.
    /// </summary>
    public int? MaxResults { get; init; }
}
