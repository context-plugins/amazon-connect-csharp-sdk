using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchAgentStatuses operation.
/// </summary>
public sealed record SearchAgentStatusesOperationRequest
{
    public SearchAgentStatusesRequest? Body { get; init; }
}
