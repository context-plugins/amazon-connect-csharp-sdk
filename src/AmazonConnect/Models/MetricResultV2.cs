using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record MetricResultV2
{
    /// <summary>
    /// The dimension for the metrics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Dimensions")]
    public IReadOnlyDictionary<string, string>? Dimensions
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricInterval")]
    public MetricInterval? MetricInterval { get; init; }

    /// <summary>
    /// The set of metrics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Collections")]
    public IReadOnlyList<MetricDataV2>? Collections { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MetricResultV2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Dimensions.ValueEquals(other.Dimensions)
            && MetricInterval.ValueEquals(other.MetricInterval)
            && Collections.ValueEquals(other.Collections)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Dimensions);
        hash.AddValue(MetricInterval);
        hash.AddValue(Collections);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
