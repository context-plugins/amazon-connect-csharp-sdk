using AmazonConnect.Models;

namespace AmazonConnect.Requests.CalculatedAttributes;

/// <summary>
/// The inputs of the CreateCalculatedAttributeDefinition operation.
/// </summary>
public sealed record CreateCalculatedAttributeDefinitionRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique name of the calculated attribute.
    /// </summary>
    public required string CalculatedAttributeName { get; init; }

    public DomainsCalculatedAttributesRequest? Body { get; init; }
}
