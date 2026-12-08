using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the UpdateQueueStatus operation.
/// </summary>
public sealed record UpdateQueueStatusRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier for the queue.
    /// </summary>
    public required string QueueId { get; init; }

    public QueuesStatusRequest? Body { get; init; }
}
