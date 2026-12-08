using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record MetricV2
{
    /// <summary>
    /// The name of the metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// Contains information about the threshold for service level metrics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Threshold")]
    public IReadOnlyList<ThresholdV2>? Threshold { get; init; }

    /// <summary>
    /// Historical metrics or custom metrics can be referenced via this field. This field is a valid Connect Customer Arn or a UUID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricId")]
    public string? MetricId { get; init; }

    /// <summary>
    /// Contains the filters to be used when returning data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricFilters")]
    public IReadOnlyList<MetricFilterV2>? MetricFilters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MetricV2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Threshold.ValueEquals(other.Threshold)
            && MetricId.ValueEquals(other.MetricId)
            && MetricFilters.ValueEquals(other.MetricFilters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Threshold);
        hash.AddValue(MetricId);
        hash.AddValue(MetricFilters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
