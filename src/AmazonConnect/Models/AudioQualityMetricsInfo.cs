using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record AudioQualityMetricsInfo
{
    /// <summary>
    /// Number measuring the estimated quality of the media connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QualityScore")]
    public double? QualityScore { get; init; }

    /// <summary>
    /// List of potential issues causing degradation of quality on a media connection. If the service did not detect any potential quality issues the list is empty. Valid values: HighPacketLoss | HighRoundTripTime | HighJitterBuffer
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PotentialQualityIssues")]
    public IReadOnlyList<string>? PotentialQualityIssues { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AudioQualityMetricsInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QualityScore.ValueEquals(other.QualityScore)
            && PotentialQualityIssues.ValueEquals(other.PotentialQualityIssues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QualityScore);
        hash.AddValue(PotentialQualityIssues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
