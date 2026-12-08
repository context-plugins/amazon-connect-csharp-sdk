namespace AmazonConnect.Requests.RecommenderSchemas;

/// <summary>
/// The inputs of the DeleteRecommenderSchema operation.
/// </summary>
public sealed record DeleteRecommenderSchemaRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the recommender schema to delete.
    /// </summary>
    public required string RecommenderSchemaName { get; init; }
}
