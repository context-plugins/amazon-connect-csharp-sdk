namespace AmazonConnect.Requests.AttributesApi;

/// <summary>
/// The inputs of the ListObjectTypeAttributes operation.
/// </summary>
public sealed record ListObjectTypeAttributesRequest
{
    /// <summary>
    /// The unique identifier of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the profile object type.
    /// </summary>
    public required string ObjectTypeName { get; init; }

    /// <summary>
    /// The pagination token from the previous call.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of objects returned per page.
    /// </summary>
    public int? MaxResults { get; init; }
}
