using AmazonConnect.Models;

namespace AmazonConnect.Requests.Profiles;

/// <summary>
/// The inputs of the ListProfileObjects operation.
/// </summary>
public sealed record ListProfileObjectsRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The pagination token from the previous call to ListProfileObjects.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of objects returned per page.
    /// </summary>
    public int? MaxResults { get; init; }

    public DomainsProfilesObjectsRequest? Body { get; init; }
}
