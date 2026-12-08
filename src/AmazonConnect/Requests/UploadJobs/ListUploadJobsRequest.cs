namespace AmazonConnect.Requests.UploadJobs;

/// <summary>
/// The inputs of the ListUploadJobs operation.
/// </summary>
public sealed record ListUploadJobsRequest
{
    /// <summary>
    /// The unique name of the domain to list upload jobs for.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The maximum number of upload jobs to return per page.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The pagination token from the previous call to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
