using AmazonConnect.Models;

namespace AmazonConnect.Requests.RelatedItems;

/// <summary>
/// The inputs of the UpdateRelatedItem operation.
/// </summary>
public sealed record UpdateRelatedItemRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    /// <summary>
    /// A unique identifier of the case.
    /// </summary>
    public required string CaseId { get; init; }

    /// <summary>
    /// Unique identifier of a related item.
    /// </summary>
    public required string RelatedItemId { get; init; }

    public DomainsCasesRelatedItemsRelatedItemIdRequest? Body { get; init; }
}
