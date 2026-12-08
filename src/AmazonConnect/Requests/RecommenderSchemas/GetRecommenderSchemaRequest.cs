namespace AmazonConnect.Requests.RecommenderSchemas;

/// <summary>
/// The inputs of the GetRecommenderSchema operation.
/// </summary>
public sealed record GetRecommenderSchemaRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the recommender schema to retrieve.
    /// </summary>
    public required string RecommenderSchemaName { get; init; }
}
