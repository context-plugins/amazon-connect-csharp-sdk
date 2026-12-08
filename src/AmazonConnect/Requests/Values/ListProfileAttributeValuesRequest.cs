namespace AmazonConnect.Requests.Values;

/// <summary>
/// The inputs of the ListProfileAttributeValues operation.
/// </summary>
public sealed record ListProfileAttributeValuesRequest
{
    /// <summary>
    /// The unique identifier of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The attribute name.
    /// </summary>
    public required string AttributeName { get; init; }
}
