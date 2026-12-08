using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationAcknowledgementSummary
{
    /// <summary>
    /// The time when an agent acknowledged the evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcknowledgedTime")]
    public DateTimeOffset? AcknowledgedTime { get; init; }

    /// <summary>
    /// The agent who acknowledged the evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcknowledgedBy")]
    public string? AcknowledgedBy { get; init; }

    /// <summary>
    /// A comment from the agent when they confirmed they acknowledged the evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcknowledgerComment")]
    public string? AcknowledgerComment { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
