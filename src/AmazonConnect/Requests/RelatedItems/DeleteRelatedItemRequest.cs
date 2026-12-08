namespace AmazonConnect.Requests.RelatedItems;

/// <summary>
/// The inputs of the DeleteRelatedItem operation.
/// </summary>
public sealed record DeleteRelatedItemRequest
{
    /// <summary>
    /// A unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    /// <summary>
    /// A unique identifier of the case.
    /// </summary>
    public required string CaseId { get; init; }

    /// <summary>
    /// A unique identifier of a related item.
    /// </summary>
    public required string RelatedItemId { get; init; }
}
