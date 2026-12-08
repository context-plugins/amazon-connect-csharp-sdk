using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record RoutingProfileQueueConfigSummary
{
    /// <summary>
    /// The identifier for the queue.
    /// </summary>
    [JsonPropertyName("QueueId")]
    public required string QueueId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the queue.
    /// </summary>
    [JsonPropertyName("QueueArn")]
    public required string QueueArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the queue.
    /// </summary>
    [JsonPropertyName("QueueName")]
    public required string QueueName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The order in which contacts are to be handled for the queue. For more information, see Queues: priority and delay.
    /// </summary>
    [JsonPropertyName("Priority")]
    public required int Priority { get; init; }

    /// <summary>
    /// The delay, in seconds, that a contact should be in the queue before they are routed to an available agent. For more information, see Queues: priority and delay in the Connect Customer Administrator Guide.
    /// </summary>
    [JsonPropertyName("Delay")]
    public required int Delay { get; init; }

    /// <summary>
    /// The channels this queue supports.
    /// </summary>
    [JsonPropertyName("Channel")]
    public required ChannelAmazonConnectServiceQueuesApi Channel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
