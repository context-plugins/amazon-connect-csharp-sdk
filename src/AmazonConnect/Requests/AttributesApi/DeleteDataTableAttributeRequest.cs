namespace AmazonConnect.Requests.AttributesApi;

/// <summary>
/// The inputs of the DeleteDataTableAttribute operation.
/// </summary>
public sealed record DeleteDataTableAttributeRequest
{
    /// <summary>
    /// The unique identifier for the Amazon Connect instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The unique identifier for the data table.
    /// </summary>
    public required string DataTableId { get; init; }

    /// <summary>
    /// The name of the attribute to delete.
    /// </summary>
    public required string AttributeName { get; init; }
}
