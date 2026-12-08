using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record TrainingMetrics
{
    /// <summary>
    /// The timestamp when these training metrics were recorded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Time")]
    public DateTimeOffset? Time { get; init; }

    /// <summary>
    /// A collection of performance metrics and statistics from the training process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Metrics")]
    public IReadOnlyDictionary<string, double>? Metrics
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The name of the recommender version that produced these training metrics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecommenderVersionName")]
    public string? RecommenderVersionName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TrainingMetrics? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Time.ValueEquals(other.Time)
            && Metrics.ValueEquals(other.Metrics)
            && RecommenderVersionName.ValueEquals(other.RecommenderVersionName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Time);
        hash.AddValue(Metrics);
        hash.AddValue(RecommenderVersionName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
