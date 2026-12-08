using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record SearchMetricsResponse
{
    /// <summary>
    /// The metrics that matched the search criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Metrics")]
    public IReadOnlyList<MetricDefinitionAmazonConnectServiceOperationsApi>? Metrics { get; init; }

    /// <summary>
    /// If there are additional results, this is the token for the next set of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The approximate total number of metrics that matched your search criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApproximateTotalCount")]
    public int? ApproximateTotalCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SearchMetricsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Metrics.ValueEquals(other.Metrics)
            && NextToken.ValueEquals(other.NextToken)
            && ApproximateTotalCount.ValueEquals(other.ApproximateTotalCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Metrics);
        hash.AddValue(NextToken);
        hash.AddValue(ApproximateTotalCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
