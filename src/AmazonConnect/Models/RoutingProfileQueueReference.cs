using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record RoutingProfileQueueReference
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
    /// The channels agents can handle in the Contact Control Panel (CCP) for this routing profile.
    /// </summary>
    [JsonPropertyName("Channel")]
    public required ChannelRoutingProfileQueueReference Channel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
