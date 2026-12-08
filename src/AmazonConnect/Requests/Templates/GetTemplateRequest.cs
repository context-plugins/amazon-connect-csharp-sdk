namespace AmazonConnect.Requests.Templates;

/// <summary>
/// The inputs of the GetTemplate operation.
/// </summary>
public sealed record GetTemplateRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    /// <summary>
    /// A unique identifier of a template.
    /// </summary>
    public required string TemplateId { get; init; }
}
