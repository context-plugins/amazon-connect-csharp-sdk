using AmazonConnect.Models;

namespace AmazonConnect.Requests.Templates;

/// <summary>
/// The inputs of the UpdateTemplate operation.
/// </summary>
public sealed record UpdateTemplateRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    /// <summary>
    /// A unique identifier for the template.
    /// </summary>
    public required string TemplateId { get; init; }

    public DomainsTemplatesRequestUpdateTemplate? Body { get; init; }
}
