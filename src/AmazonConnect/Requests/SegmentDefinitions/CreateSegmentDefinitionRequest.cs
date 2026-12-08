using AmazonConnect.Models;

namespace AmazonConnect.Requests.SegmentDefinitions;

/// <summary>
/// The inputs of the CreateSegmentDefinition operation.
/// </summary>
public sealed record CreateSegmentDefinitionRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique name of the segment definition.
    /// </summary>
    public required string SegmentDefinitionName { get; init; }

    public DomainsSegmentDefinitionsRequest? Body { get; init; }
}
