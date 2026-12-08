using AmazonConnect.Models;

namespace AmazonConnect.Requests.CalculatedAttributes;

/// <summary>
/// The inputs of the UpdateCalculatedAttributeDefinition operation.
/// </summary>
public sealed record UpdateCalculatedAttributeDefinitionRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique name of the calculated attribute.
    /// </summary>
    public required string CalculatedAttributeName { get; init; }

    public DomainsCalculatedAttributesRequestUpdateCalculatedAttributeDefinition? Body { get; init; }
}
