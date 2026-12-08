using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ListChildHoursOfOperationsResponse
{
    /// <summary>
    /// If there are additional results, this is the token for the next set of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// Information about the hours of operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChildHoursOfOperationsSummaryList")]
    public IReadOnlyList<HoursOfOperationsIdentifier>? ChildHoursOfOperationsSummaryList { get; init; }

    /// <summary>
    /// The timestamp when this resource was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    /// <summary>
    /// The Amazon Web Services Region where this resource was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedRegion")]
    public string? LastModifiedRegion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListChildHoursOfOperationsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NextToken.ValueEquals(other.NextToken)
            && ChildHoursOfOperationsSummaryList.ValueEquals(other.ChildHoursOfOperationsSummaryList)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && LastModifiedRegion.ValueEquals(other.LastModifiedRegion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NextToken);
        hash.AddValue(ChildHoursOfOperationsSummaryList);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(LastModifiedRegion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
