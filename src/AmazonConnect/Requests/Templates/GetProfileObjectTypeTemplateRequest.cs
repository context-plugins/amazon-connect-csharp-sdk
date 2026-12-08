namespace AmazonConnect.Requests.Templates;

/// <summary>
/// The inputs of the GetProfileObjectTypeTemplate operation.
/// </summary>
public sealed record GetProfileObjectTypeTemplateRequest
{
    /// <summary>
    /// A unique identifier for the object template.
    /// </summary>
    public required string TemplateId { get; init; }
}
