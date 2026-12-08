using AmazonConnect.Models;

namespace AmazonConnect.Requests.AgentStatusApi;

/// <summary>
/// The inputs of the CreateAgentStatus operation.
/// </summary>
public sealed record CreateAgentStatusRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public AgentStatusRequest? Body { get; init; }
}
