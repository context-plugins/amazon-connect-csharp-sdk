namespace AmazonConnect.Requests.DataTables;

/// <summary>
/// The inputs of the DescribeDataTable operation.
/// </summary>
public sealed record DescribeDataTableRequest
{
    /// <summary>
    /// The unique identifier for the Amazon Connect instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The unique identifier for the data table. Must also accept the table ARN with or without a version alias. If no alias is provided, the default behavior is identical to providing the $LATEST alias.
    /// </summary>
    public required string DataTableId { get; init; }
}
