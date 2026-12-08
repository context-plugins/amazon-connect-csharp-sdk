namespace AmazonConnect.Requests.DomainObjectTypes;

/// <summary>
/// The inputs of the ListDomainObjectTypes operation.
/// </summary>
public sealed record ListDomainObjectTypesRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The maximum number of domain object types returned per page.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The pagination token from the previous call to ListDomainObjectTypes.
    /// </summary>
    public string? NextToken { get; init; }
}
