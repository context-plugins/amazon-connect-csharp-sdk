namespace AmazonConnect.Requests.CalculatedAttributes;

/// <summary>
/// The inputs of the ListCalculatedAttributesForProfile operation.
/// </summary>
public sealed record ListCalculatedAttributesForProfileRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique identifier of a customer profile.
    /// </summary>
    public required string ProfileId { get; init; }

    /// <summary>
    /// The pagination token from the previous call to ListCalculatedAttributesForProfile.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of calculated attributes returned per page.
    /// </summary>
    public int? MaxResults { get; init; }
}
