using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ListTrafficDistributionGroupsResponse
{
    /// <summary>
    /// If there are additional results, this is the token for the next set of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// A list of traffic distribution groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrafficDistributionGroupSummaryList")]
    public IReadOnlyList<TrafficDistributionGroupSummary>? TrafficDistributionGroupSummaryList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListTrafficDistributionGroupsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NextToken.ValueEquals(other.NextToken)
            && TrafficDistributionGroupSummaryList.ValueEquals(other.TrafficDistributionGroupSummaryList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NextToken);
        hash.AddValue(TrafficDistributionGroupSummaryList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
