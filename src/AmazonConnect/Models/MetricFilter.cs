using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record MetricFilter
{
    /// <summary>
    /// The key identifying the field to filter on.
    /// </summary>
    [JsonPropertyName("MetricFilterKey")]
    public required string MetricFilterKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether the filter condition is negated. When set to true, the filter excludes matching data instead of including it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Negate")]
    public bool? Negate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberCondition")]
    public MetricFilterNumberCondition? NumberCondition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StringCondition")]
    public MetricFilterStringCondition? StringCondition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BooleanCondition")]
    public MetricFilterBooleanCondition? BooleanCondition { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
