using AmazonConnect.Models;

namespace AmazonConnect.Requests.Values;

/// <summary>
/// The inputs of the BatchDescribeDataTableValue operation.
/// </summary>
public sealed record BatchDescribeDataTableValueRequest
{
    /// <summary>
    /// The unique identifier for the Amazon Connect instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The unique identifier for the data table. Must also accept the table ARN with or without a version alias.
    /// </summary>
    public required string DataTableId { get; init; }

    public DataTablesValuesDescribeRequest? Body { get; init; }
}
