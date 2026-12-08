namespace AmazonConnect.Requests.ObjectTypes;

/// <summary>
/// The inputs of the GetProfileObjectType operation.
/// </summary>
public sealed record GetProfileObjectTypeRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the profile object type.
    /// </summary>
    public required string ObjectTypeName { get; init; }
}
