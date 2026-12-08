namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the GetWorkflowSteps operation.
/// </summary>
public sealed record GetWorkflowStepsRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// Unique identifier for the workflow.
    /// </summary>
    public required string WorkflowId { get; init; }

    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response in the next request to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return per page.
    /// </summary>
    public int? MaxResults { get; init; }
}
