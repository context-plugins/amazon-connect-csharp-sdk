using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchResourceTags operation.
/// </summary>
public sealed record SearchResourceTagsOperationRequest
{
    public SearchResourceTagsRequest? Body { get; init; }
}
