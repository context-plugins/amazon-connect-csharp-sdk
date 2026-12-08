using System.Collections.Generic;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the ListFieldOptions operation.
/// </summary>
public sealed record ListFieldOptionsRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    /// <summary>
    /// The unique identifier of a field.
    /// </summary>
    public required string FieldId { get; init; }

    /// <summary>
    /// The maximum number of results to return per page.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response in the next request to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// A list of FieldOption values to filter on for ListFieldOptions.
    /// </summary>
    public IReadOnlyList<string>? Values { get; init; }
}
