namespace AmazonConnect.Requests.SegmentDefinitions;

/// <summary>
/// The inputs of the ListSegmentDefinitions operation.
/// </summary>
public sealed record ListSegmentDefinitionsRequest
{
    /// <summary>
    /// The unique identifier of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The maximum number of objects returned per page.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The pagination token from the previous call.
    /// </summary>
    public string? NextToken { get; init; }
}
