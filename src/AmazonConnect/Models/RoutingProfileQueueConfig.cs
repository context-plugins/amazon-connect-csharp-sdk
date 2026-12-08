using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record RoutingProfileQueueConfig
{
    [JsonPropertyName("QueueReference")]
    public required RoutingProfileQueueReference QueueReference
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
    /// The delay, in seconds, a contact should be in the queue before they are routed to an available agent. For more information, see Queues: priority and delay in the Connect Customer Administrator Guide.
    /// </summary>
    [JsonPropertyName("Delay")]
    public required int Delay { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
