using AmazonConnect.Models;

namespace AmazonConnect.Requests.Profiles;

/// <summary>
/// The inputs of the ListProfileHistoryRecords operation.
/// </summary>
public sealed record ListProfileHistoryRecordsRequest
{
    /// <summary>
    /// The unique name of the domain for which to return profile history records.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response in the next request to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return per page.
    /// </summary>
    public int? MaxResults { get; init; }

    public DomainsProfilesHistoryRecordsRequest? Body { get; init; }
}
