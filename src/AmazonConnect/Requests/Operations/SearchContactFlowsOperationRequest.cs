using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchContactFlows operation.
/// </summary>
public sealed record SearchContactFlowsOperationRequest
{
    public SearchContactFlowsRequest? Body { get; init; }
}
