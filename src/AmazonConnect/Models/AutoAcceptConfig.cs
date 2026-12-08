using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record AutoAcceptConfig
{
    /// <summary>
    /// The channel for this auto-accept configuration. Valid values: VOICE, CHAT, TASK, EMAIL.
    /// </summary>
    [JsonPropertyName("Channel")]
    public required ChannelAutoAcceptConfig Channel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether auto-accept is enabled for this channel. When enabled, available agents are automatically connected to contacts from this channel.
    /// </summary>
    [JsonPropertyName("AutoAccept")]
    public required bool AutoAccept { get; init; }

    /// <summary>
    /// Indicates whether auto-accept is enabled for agent-first callbacks. This setting only applies to the VOICE channel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgentFirstCallbackAutoAccept")]
    public bool? AgentFirstCallbackAutoAccept { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
