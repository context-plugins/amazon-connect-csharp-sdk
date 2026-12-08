namespace AmazonConnect.Requests.CalculatedAttributes;

/// <summary>
/// The inputs of the DeleteCalculatedAttributeDefinition operation.
/// </summary>
public sealed record DeleteCalculatedAttributeDefinitionRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique name of the calculated attribute.
    /// </summary>
    public required string CalculatedAttributeName { get; init; }
}
