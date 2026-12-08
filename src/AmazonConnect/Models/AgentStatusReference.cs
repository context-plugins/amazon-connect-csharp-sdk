using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record AgentStatusReference
{
    /// <summary>
    /// The start timestamp of the agent's status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusStartTimestamp")]
    public DateTimeOffset? StatusStartTimestamp { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the agent's status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusArn")]
    public string? StatusArn { get; init; }

    /// <summary>
    /// The name of the agent status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusName")]
    public string? StatusName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
