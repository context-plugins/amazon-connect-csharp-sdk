using AmazonConnect.Models;

namespace AmazonConnect.Requests.Integrations;

/// <summary>
/// The inputs of the PutIntegration operation.
/// </summary>
public sealed record PutIntegrationRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    public DomainsIntegrationsRequestPutIntegration? Body { get; init; }
}
