using AmazonConnect.Models;

namespace AmazonConnect.Requests.AttributesApi;

/// <summary>
/// The inputs of the UpdateDataTableAttribute operation.
/// </summary>
public sealed record UpdateDataTableAttributeRequest
{
    /// <summary>
    /// The unique identifier for the Amazon Connect instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The unique identifier for the data table. Must also accept the table ARN with or without a version alias.
    /// </summary>
    public required string DataTableId { get; init; }

    /// <summary>
    /// The current name of the attribute to update. Used as an identifier since attribute names can be changed.
    /// </summary>
    public required string AttributeName { get; init; }

    public DataTablesAttributesAttributeNameRequest? Body { get; init; }
}
