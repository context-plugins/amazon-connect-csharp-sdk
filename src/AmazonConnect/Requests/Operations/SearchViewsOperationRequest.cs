using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchViews operation.
/// </summary>
public sealed record SearchViewsOperationRequest
{
    public SearchViewsRequest? Body { get; init; }
}
