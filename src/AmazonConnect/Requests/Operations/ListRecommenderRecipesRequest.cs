namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the ListRecommenderRecipes operation.
/// </summary>
public sealed record ListRecommenderRecipesRequest
{
    /// <summary>
    /// The maximum number of recommender recipes to return in the response. The default value is 100.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token received from a previous ListRecommenderRecipes call to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
