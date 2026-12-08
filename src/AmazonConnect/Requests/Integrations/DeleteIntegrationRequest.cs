using AmazonConnect.Models;

namespace AmazonConnect.Requests.Integrations;

/// <summary>
/// The inputs of the DeleteIntegration operation.
/// </summary>
public sealed record DeleteIntegrationRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    public DomainsIntegrationsDeleteRequest? Body { get; init; }
}
