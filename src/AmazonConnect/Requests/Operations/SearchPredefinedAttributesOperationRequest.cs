using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchPredefinedAttributes operation.
/// </summary>
public sealed record SearchPredefinedAttributesOperationRequest
{
    public SearchPredefinedAttributesRequest? Body { get; init; }
}
