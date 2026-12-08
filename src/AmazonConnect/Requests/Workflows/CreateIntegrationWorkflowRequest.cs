using AmazonConnect.Models;

namespace AmazonConnect.Requests.Workflows;

/// <summary>
/// The inputs of the CreateIntegrationWorkflow operation.
/// </summary>
public sealed record CreateIntegrationWorkflowRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    public DomainsWorkflowsIntegrationsRequest? Body { get; init; }
}
