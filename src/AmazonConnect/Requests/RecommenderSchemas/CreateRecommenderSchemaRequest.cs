using AmazonConnect.Models;

namespace AmazonConnect.Requests.RecommenderSchemas;

/// <summary>
/// The inputs of the CreateRecommenderSchema operation.
/// </summary>
public sealed record CreateRecommenderSchemaRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the recommender schema. The name must be unique within the domain.
    /// </summary>
    public required string RecommenderSchemaName { get; init; }

    public DomainsRecommenderSchemasRequest? Body { get; init; }
}
