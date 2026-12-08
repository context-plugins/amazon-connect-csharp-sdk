using AmazonConnect.Models;

namespace AmazonConnect.Requests.Values;

/// <summary>
/// The inputs of the UpdateDataTablePrimaryValues operation.
/// </summary>
public sealed record UpdateDataTablePrimaryValuesRequest
{
    /// <summary>
    /// The unique identifier for the Amazon Connect instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The unique identifier for the data table. Must also accept the table ARN with or without a version alias. If the version is provided as part of the identifier or ARN, the version must be one of the two available system managed aliases, $SAVED or $LATEST.
    /// </summary>
    public required string DataTableId { get; init; }

    public DataTablesValuesUpdatePrimaryRequest? Body { get; init; }
}
