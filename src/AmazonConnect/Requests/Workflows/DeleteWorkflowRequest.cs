namespace AmazonConnect.Requests.Workflows;

/// <summary>
/// The inputs of the DeleteWorkflow operation.
/// </summary>
public sealed record DeleteWorkflowRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// Unique identifier for the workflow.
    /// </summary>
    public required string WorkflowId { get; init; }
}
