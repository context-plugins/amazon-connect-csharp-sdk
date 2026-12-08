using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record EvaluationFormScoreThreshold
{
    /// <summary>
    /// The performance category name.
    /// </summary>
    [JsonPropertyName("PerformanceCategory")]
    public required PerformanceCategoryEvaluationFormScoreThreshold PerformanceCategory
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The minimum score percentage for the performance category.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinScorePercentage")]
    public double? MinScorePercentage { get; init; }

    /// <summary>
    /// The maximum score percentage for the performance category.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxScorePercentage")]
    public double? MaxScorePercentage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
