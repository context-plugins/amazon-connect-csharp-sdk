namespace AmazonConnect.Requests.Templates;

/// <summary>
/// The inputs of the ListProfileObjectTypeTemplates operation.
/// </summary>
public sealed record ListProfileObjectTypeTemplatesRequest
{
    /// <summary>
    /// The pagination token from the previous ListObjectTypeTemplates API call.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of objects returned per page.
    /// </summary>
    public int? MaxResults { get; init; }
}
