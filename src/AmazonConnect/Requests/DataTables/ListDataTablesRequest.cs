namespace AmazonConnect.Requests.DataTables;

/// <summary>
/// The inputs of the ListDataTables operation.
/// </summary>
public sealed record ListDataTablesRequest
{
    /// <summary>
    /// The unique identifier for the Amazon Connect instance whose data tables should be listed.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// Specify the pagination token from a previous request to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of data tables to return in one page of results.
    /// </summary>
    public int? MaxResults { get; init; }
}
