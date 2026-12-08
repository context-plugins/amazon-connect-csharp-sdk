using System.Collections.Generic;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the ListTemplates operation.
/// </summary>
public sealed record ListTemplatesRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    /// <summary>
    /// The maximum number of results to return per page.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response in the next request to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// A list of status values to filter on.
    /// </summary>
    public IReadOnlyList<string>? Status { get; init; }
}
