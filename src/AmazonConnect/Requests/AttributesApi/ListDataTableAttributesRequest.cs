using AmazonConnect.Models;

namespace AmazonConnect.Requests.AttributesApi;

/// <summary>
/// The inputs of the ListDataTableAttributes operation.
/// </summary>
public sealed record ListDataTableAttributesRequest
{
    /// <summary>
    /// The unique identifier for the Amazon Connect instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The unique identifier for the data table whose attributes should be listed.
    /// </summary>
    public required string DataTableId { get; init; }

    /// <summary>
    /// Specify the pagination token from a previous request to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of data table attributes to return in one page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    public DataTablesAttributesRequestListDataTableAttributes? Body { get; init; }
}
