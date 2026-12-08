namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the GetObjectTypeAttributeStatistics operation.
/// </summary>
public sealed record GetObjectTypeAttributeStatisticsRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique name of the domain object type.
    /// </summary>
    public required string ObjectTypeName { get; init; }

    /// <summary>
    /// The attribute name.
    /// </summary>
    public required string AttributeName { get; init; }
}
