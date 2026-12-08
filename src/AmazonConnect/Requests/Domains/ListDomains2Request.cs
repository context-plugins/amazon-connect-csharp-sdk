namespace AmazonConnect.Requests.Domains;

/// <summary>
/// The inputs of the ListDomains2 operation.
/// </summary>
public sealed record ListDomains2Request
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
