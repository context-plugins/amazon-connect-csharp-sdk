using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationAcknowledgement
{
    /// <summary>
    /// When the agent acknowledged the evaluation.
    /// </summary>
    [JsonPropertyName("AcknowledgedTime")]
    public required DateTimeOffset AcknowledgedTime { get; init; }

    /// <summary>
    /// The agent who acknowledged the evaluation.
    /// </summary>
    [JsonPropertyName("AcknowledgedBy")]
    public required string AcknowledgedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A comment from the agent when they confirmed they acknowledged the evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcknowledgerComment")]
    public string? AcknowledgerComment { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
