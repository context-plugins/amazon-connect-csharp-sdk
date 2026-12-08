using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EnrollmentJobFraudDetectionConfig
{
    /// <summary>
    /// The action to take when the given speaker is flagged by the fraud detection system. The default value is FAIL, which fails the speaker enrollment. Changing this value to IGNORE results in the speaker being enrolled even if they are flagged by the fraud detection system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FraudDetectionAction")]
    public string? FraudDetectionAction { get; init; }

    /// <summary>
    /// Threshold value for determining whether the speaker is a high risk to be fraudulent. If the detected risk score calculated by Voice ID is greater than or equal to the threshold, the speaker is considered a fraudster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RiskThreshold")]
    public int? RiskThreshold { get; init; }

    /// <summary>
    /// The identifier of watchlists against which fraud detection is performed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WatchlistIds")]
    public IReadOnlyList<string>? WatchlistIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EnrollmentJobFraudDetectionConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FraudDetectionAction.ValueEquals(other.FraudDetectionAction)
            && RiskThreshold.ValueEquals(other.RiskThreshold)
            && WatchlistIds.ValueEquals(other.WatchlistIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FraudDetectionAction);
        hash.AddValue(RiskThreshold);
        hash.AddValue(WatchlistIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
