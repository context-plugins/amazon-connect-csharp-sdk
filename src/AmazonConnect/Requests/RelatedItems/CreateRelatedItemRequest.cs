using AmazonConnect.Models;

namespace AmazonConnect.Requests.RelatedItems;

/// <summary>
/// The inputs of the CreateRelatedItem operation.
/// </summary>
public sealed record CreateRelatedItemRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    /// <summary>
    /// A unique identifier of the case.
    /// </summary>
    public required string CaseId { get; init; }

    public DomainsCasesRelatedItemsRequest? Body { get; init; }
}
