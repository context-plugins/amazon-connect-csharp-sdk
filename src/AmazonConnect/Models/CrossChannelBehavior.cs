using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record CrossChannelBehavior
{
    /// <summary>
    /// Specifies the other channels that can be routed to an agent handling their current channel.
    /// </summary>
    [JsonPropertyName("BehaviorType")]
    public required BehaviorType BehaviorType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
