using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ScheduledExecutions
{
    /// <summary>
    /// The timestamp of the next scheduled execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextExecutedAt")]
    public DateTimeOffset? NextExecutedAt { get; init; }

    /// <summary>
    /// The timestamp of the last successful scheduled execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastExecutedAt")]
    public DateTimeOffset? LastExecutedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
