namespace AmazonConnect.Requests.ObjectTypes;

/// <summary>
/// The inputs of the ListProfileObjectTypes operation.
/// </summary>
public sealed record ListProfileObjectTypesRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// Identifies the next page of results to return.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of objects returned per page.
    /// </summary>
    public int? MaxResults { get; init; }
}
