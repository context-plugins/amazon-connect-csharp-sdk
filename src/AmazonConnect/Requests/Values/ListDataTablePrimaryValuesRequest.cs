using AmazonConnect.Models;

namespace AmazonConnect.Requests.Values;

/// <summary>
/// The inputs of the ListDataTablePrimaryValues operation.
/// </summary>
public sealed record ListDataTablePrimaryValuesRequest
{
    /// <summary>
    /// The unique identifier for the Amazon Connect instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The unique identifier for the data table whose primary values should be listed.
    /// </summary>
    public required string DataTableId { get; init; }

    /// <summary>
    /// Specify the pagination token from a previous request to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of data table primary values to return in one page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    public DataTablesValuesListPrimaryRequest? Body { get; init; }
}
