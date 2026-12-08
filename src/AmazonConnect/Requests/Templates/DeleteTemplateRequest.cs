namespace AmazonConnect.Requests.Templates;

/// <summary>
/// The inputs of the DeleteTemplate operation.
/// </summary>
public sealed record DeleteTemplateRequest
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
