using AmazonConnect.Models;

namespace AmazonConnect.Requests.DataTables;

/// <summary>
/// The inputs of the UpdateDataTableMetadata operation.
/// </summary>
public sealed record UpdateDataTableMetadataRequest
{
    /// <summary>
    /// The unique identifier for the Amazon Connect instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The unique identifier for the data table. Must also accept the table ARN with or without a version alias. If the version is provided as part of the identifier or ARN, the version must be $LATEST. Providing any other alias fails with an error.
    /// </summary>
    public required string DataTableId { get; init; }

    public DataTablesRequestUpdateDataTableMetadata? Body { get; init; }
}
