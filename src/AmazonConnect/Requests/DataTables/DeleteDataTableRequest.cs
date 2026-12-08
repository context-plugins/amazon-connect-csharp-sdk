namespace AmazonConnect.Requests.DataTables;

/// <summary>
/// The inputs of the DeleteDataTable operation.
/// </summary>
public sealed record DeleteDataTableRequest
{
    /// <summary>
    /// The unique identifier for the Amazon Connect instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The unique identifier for the data table to delete. Must also accept the table ARN. Fails with an error if the version is provided and is not $LATEST.
    /// </summary>
    public required string DataTableId { get; init; }
}
