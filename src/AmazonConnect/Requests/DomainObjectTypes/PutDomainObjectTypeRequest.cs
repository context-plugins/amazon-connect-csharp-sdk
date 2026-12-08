using AmazonConnect.Models;

namespace AmazonConnect.Requests.DomainObjectTypes;

/// <summary>
/// The inputs of the PutDomainObjectType operation.
/// </summary>
public sealed record PutDomainObjectTypeRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique name of the domain object type.
    /// </summary>
    public required string ObjectTypeName { get; init; }

    public DomainsDomainObjectTypesRequest? Body { get; init; }
}
