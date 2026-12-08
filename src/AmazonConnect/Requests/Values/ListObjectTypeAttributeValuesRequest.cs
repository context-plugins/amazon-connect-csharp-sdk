namespace AmazonConnect.Requests.Values;

/// <summary>
/// The inputs of the ListObjectTypeAttributeValues operation.
/// </summary>
public sealed record ListObjectTypeAttributeValuesRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique name of the domain object type.
    /// </summary>
    public required string ObjectTypeName { get; init; }

    /// <summary>
    /// The attribute name.
    /// </summary>
    public required string AttributeName { get; init; }

    /// <summary>
    /// The pagination token from the previous call.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of objects returned per page. Valid Range: Minimum value of 1. Maximum value of 100. If not provided default as 100.
    /// </summary>
    public int? MaxResults { get; init; }
}
