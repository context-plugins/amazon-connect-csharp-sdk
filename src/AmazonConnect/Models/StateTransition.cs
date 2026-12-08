using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record StateTransition
{
    /// <summary>
    /// The state of the transition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonConnectServiceContactsApi? State { get; init; }

    /// <summary>
    /// The date and time when the state started in UTC time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateStartTimestamp")]
    public DateTimeOffset? StateStartTimestamp { get; init; }

    /// <summary>
    /// The date and time when the state ended in UTC time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateEndTimestamp")]
    public DateTimeOffset? StateEndTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
