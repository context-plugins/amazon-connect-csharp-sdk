using AmazonConnect.Models;

namespace AmazonConnect.Requests.Workflows;

/// <summary>
/// The inputs of the ListWorkflows operation.
/// </summary>
public sealed record ListWorkflowsRequest
{
    /// <summary>
    /// The unique name of the domain.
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

    public DomainsWorkflowsRequest? Body { get; init; }
}
