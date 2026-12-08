using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record AfterContactWorkConfigPerChannel
{
    /// <summary>
    /// The channel for this ACW timeout configuration. Valid values: VOICE, CHAT, TASK, EMAIL.
    /// </summary>
    [JsonPropertyName("Channel")]
    public required Channel Channel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("AfterContactWorkConfig")]
    public required AfterContactWorkConfig AfterContactWorkConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgentFirstCallbackAfterContactWorkConfig")]
    public AfterContactWorkConfig? AgentFirstCallbackAfterContactWorkConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
