using AmazonConnect.Models;

namespace AmazonConnect.Requests.Integrations;

/// <summary>
/// The inputs of the GetIntegration operation.
/// </summary>
public sealed record GetIntegrationRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    public DomainsIntegrationsRequest? Body { get; init; }
}
