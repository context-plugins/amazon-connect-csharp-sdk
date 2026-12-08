using AmazonConnect.Models;

namespace AmazonConnect.Requests.DataTables;

/// <summary>
/// The inputs of the CreateDataTable operation.
/// </summary>
public sealed record CreateDataTableRequest
{
    /// <summary>
    /// The unique identifier for the Amazon Connect instance where the data table will be created.
    /// </summary>
    public required string InstanceId { get; init; }

    public DataTablesRequest? Body { get; init; }
}
