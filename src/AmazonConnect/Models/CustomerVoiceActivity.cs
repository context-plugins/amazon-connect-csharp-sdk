using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CustomerVoiceActivity
{
    /// <summary>
    /// Timestamp that measures the beginning of the customer greeting from an outbound voice call.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GreetingStartTimestamp")]
    public DateTimeOffset? GreetingStartTimestamp { get; init; }

    /// <summary>
    /// Timestamp that measures the end of the customer greeting from an outbound voice call.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GreetingEndTimestamp")]
    public DateTimeOffset? GreetingEndTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
