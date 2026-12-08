using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record RoutingProfileManualAssignmentQueueConfigSummary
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
    /// The channels this queue supports. Valid Values: CHAT | TASK | EMAIL VOICE is not supported. The information shown below is incorrect. We're working to correct it.
    /// </summary>
    [JsonPropertyName("Channel")]
    public required ChannelRoutingProfileManualAssignmentQueueConfigSummary Channel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
