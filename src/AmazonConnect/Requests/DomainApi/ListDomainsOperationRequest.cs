namespace AmazonConnect.Requests.DomainApi;

/// <summary>
/// The inputs of the ListDomains operation.
/// </summary>
public sealed record ListDomainsOperationRequest
{
    /// <summary>
    /// The pagination token from the previous ListDomain API call.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of objects returned per page.
    /// </summary>
    public int? MaxResults { get; init; }
}
