namespace AmazonConnect.Requests.RecommenderSchemas;

/// <summary>
/// The inputs of the ListRecommenderSchemas operation.
/// </summary>
public sealed record ListRecommenderSchemasRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The maximum number of recommender schemas to return in the response. The default value is 100.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token received from a previous ListRecommenderSchemas call to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
