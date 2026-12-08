using AmazonConnect.Models;

namespace AmazonConnect.Requests.Profiles;

/// <summary>
/// The inputs of the SearchProfiles operation.
/// </summary>
public sealed record SearchProfilesRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The pagination token from the previous SearchProfiles API call.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of objects returned per page. The default is 20 if this parameter is not included in the request.
    /// </summary>
    public int? MaxResults { get; init; }

    public DomainsProfilesSearchRequest? Body { get; init; }
}
