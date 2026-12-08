using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record EvaluationFormAiVersionLifecycle
{
    /// <summary>
    /// The status of the AI version. Valid values: Latest - The most recent AI version. Preview - An AI version available for preview. Active - An AI version that is currently available. Deprecated - An AI version that is no longer recommended for use. Removed - An AI version that is no longer available.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusEvaluationFormAiVersionLifecycle Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp for when this AI version became available.
    /// </summary>
    [JsonPropertyName("StartOfLifeTime")]
    public required DateTimeOffset StartOfLifeTime { get; init; }

    /// <summary>
    /// The timestamp when this AI version reaches or reached end of life.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndOfLifeTime")]
    public DateTimeOffset? EndOfLifeTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
