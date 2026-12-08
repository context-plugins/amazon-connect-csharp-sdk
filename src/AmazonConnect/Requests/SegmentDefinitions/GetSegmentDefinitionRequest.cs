namespace AmazonConnect.Requests.SegmentDefinitions;

/// <summary>
/// The inputs of the GetSegmentDefinition operation.
/// </summary>
public sealed record GetSegmentDefinitionRequest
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
