using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record QueueQuickConnectConfig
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
    /// The identifier of the flow.
    /// </summary>
    [JsonPropertyName("ContactFlowId")]
    public required string ContactFlowId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
