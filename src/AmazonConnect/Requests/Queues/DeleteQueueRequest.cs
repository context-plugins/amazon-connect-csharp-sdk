namespace AmazonConnect.Requests.Queues;

/// <summary>
/// The inputs of the DeleteQueue operation.
/// </summary>
public sealed record DeleteQueueRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier for the queue.
    /// </summary>
    public required string QueueId { get; init; }
}
