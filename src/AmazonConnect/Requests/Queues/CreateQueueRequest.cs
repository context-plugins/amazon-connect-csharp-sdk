using AmazonConnect.Models;

namespace AmazonConnect.Requests.Queues;

/// <summary>
/// The inputs of the CreateQueue operation.
/// </summary>
public sealed record CreateQueueRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public QueuesRequest? Body { get; init; }
}
