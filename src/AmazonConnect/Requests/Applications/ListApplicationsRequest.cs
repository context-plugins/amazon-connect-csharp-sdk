using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.Applications;

/// <summary>
/// The inputs of the ListApplications operation.
/// </summary>
public sealed record ListApplicationsRequest
{
    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response in the next request to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return per page.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The type of application.
    /// </summary>
    public ApplicationTypeListApplications? ApplicationType { get; init; }
}
