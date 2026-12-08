using AmazonConnect.Models;

namespace AmazonConnect.Requests.ObjectTypes;

/// <summary>
/// The inputs of the PutProfileObjectType operation.
/// </summary>
public sealed record PutProfileObjectTypeRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the profile object type.
    /// </summary>
    public required string ObjectTypeName { get; init; }

    public DomainsObjectTypesRequest? Body { get; init; }
}
