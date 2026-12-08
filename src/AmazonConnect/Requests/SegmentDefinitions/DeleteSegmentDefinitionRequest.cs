namespace AmazonConnect.Requests.SegmentDefinitions;

/// <summary>
/// The inputs of the DeleteSegmentDefinition operation.
/// </summary>
public sealed record DeleteSegmentDefinitionRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique name of the segment definition.
    /// </summary>
    public required string SegmentDefinitionName { get; init; }
}
