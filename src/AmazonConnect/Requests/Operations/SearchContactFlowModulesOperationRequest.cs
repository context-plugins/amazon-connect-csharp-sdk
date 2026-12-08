using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchContactFlowModules operation.
/// </summary>
public sealed record SearchContactFlowModulesOperationRequest
{
    public SearchContactFlowModulesRequest? Body { get; init; }
}
