namespace AmazonConnect.Requests.DomainObjectTypes;

/// <summary>
/// The inputs of the DeleteDomainObjectType operation.
/// </summary>
public sealed record DeleteDomainObjectTypeRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique name of the domain object type.
    /// </summary>
    public required string ObjectTypeName { get; init; }
}
