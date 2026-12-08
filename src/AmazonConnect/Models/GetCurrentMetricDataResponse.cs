using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record GetCurrentMetricDataResponse
{
    /// <summary>
    /// If there are additional results, this is the token for the next set of results. The token expires after 5 minutes from the time it is created. Subsequent requests that use the token must use the same request parameters as the request that generated the token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// Information about the real-time metrics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricResults")]
    public IReadOnlyList<CurrentMetricResult>? MetricResults { get; init; }

    /// <summary>
    /// The time at which the metrics were retrieved and cached for pagination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataSnapshotTime")]
    public DateTimeOffset? DataSnapshotTime { get; init; }

    /// <summary>
    /// The total count of the result, regardless of the current page size.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApproximateTotalCount")]
    public int? ApproximateTotalCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetCurrentMetricDataResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NextToken.ValueEquals(other.NextToken)
            && MetricResults.ValueEquals(other.MetricResults)
            && DataSnapshotTime.ValueEquals(other.DataSnapshotTime)
            && ApproximateTotalCount.ValueEquals(other.ApproximateTotalCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NextToken);
        hash.AddValue(MetricResults);
        hash.AddValue(DataSnapshotTime);
        hash.AddValue(ApproximateTotalCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
