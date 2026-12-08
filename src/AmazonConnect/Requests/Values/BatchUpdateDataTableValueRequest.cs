using AmazonConnect.Models;

namespace AmazonConnect.Requests.Values;

/// <summary>
/// The inputs of the BatchUpdateDataTableValue operation.
/// </summary>
public sealed record BatchUpdateDataTableValueRequest
{
    /// <summary>
    /// The unique identifier for the Amazon Connect instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The unique identifier for the data table. Must also accept the table ARN with or without a version alias.
    /// </summary>
    public required string DataTableId { get; init; }

    public DataTablesValuesUpdateRequest? Body { get; init; }
}
