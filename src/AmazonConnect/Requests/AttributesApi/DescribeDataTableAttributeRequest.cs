namespace AmazonConnect.Requests.AttributesApi;

/// <summary>
/// The inputs of the DescribeDataTableAttribute operation.
/// </summary>
public sealed record DescribeDataTableAttributeRequest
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
    /// The name of the attribute to retrieve detailed information for.
    /// </summary>
    public required string AttributeName { get; init; }
}
