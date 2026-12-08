using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record PersistentConnectionConfig
{
    /// <summary>
    /// Configuration settings for persistent connection. Only VOICE is supported for this data type.
    /// </summary>
    [JsonPropertyName("Channel")]
    public required ChannelPersistentConnectionConfig Channel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether persistent connection is enabled. When enabled, the agent's connection is maintained after a call ends, enabling subsequent calls to connect faster.
    /// </summary>
    [JsonPropertyName("PersistentConnection")]
    public required bool PersistentConnection { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
