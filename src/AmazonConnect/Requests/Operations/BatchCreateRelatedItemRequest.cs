using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the BatchCreateRelatedItem operation.
/// </summary>
public sealed record BatchCreateRelatedItemRequest
{
    public CasesBatchCreateRelatedItemRequest? Body { get; init; }
}
