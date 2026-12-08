using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record VoiceEnhancementConfig
{
    /// <summary>
    /// The channel for this voice enhancement configuration. Only VOICE is supported for this data type.
    /// </summary>
    [JsonPropertyName("Channel")]
    public required ChannelVoiceEnhancementConfig Channel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The voice enhancement mode.
    /// </summary>
    [JsonPropertyName("VoiceEnhancementMode")]
    public required VoiceEnhancementMode VoiceEnhancementMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
