using AmazonConnect.Models;

namespace AmazonConnect.Requests.Templates;

/// <summary>
/// The inputs of the CreateTemplate operation.
/// </summary>
public sealed record CreateTemplateRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    public DomainsTemplatesRequest? Body { get; init; }
}
