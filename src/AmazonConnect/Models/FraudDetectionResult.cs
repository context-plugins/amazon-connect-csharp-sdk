using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record FraudDetectionResult
{
    /// <summary>
    /// The unique identifier for this fraud detection result. Given there can be multiple fraud detections for a given session, this field helps in identifying if the returned result is from previous streaming activity or a new result. Note that in the absence of any new streaming activity or risk threshold changes, Voice ID always returns cached Fraud Detection result for this API.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FraudDetectionResultId")]
    public string? FraudDetectionResultId { get; init; }

    /// <summary>
    /// A timestamp of when audio aggregation started for this fraud detection result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AudioAggregationStartedAt")]
    public DateTimeOffset? AudioAggregationStartedAt { get; init; }

    /// <summary>
    /// A timestamp of when audio aggregation ended for this fraud detection result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AudioAggregationEndedAt")]
    public DateTimeOffset? AudioAggregationEndedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Configuration")]
    public FraudDetectionConfiguration? Configuration { get; init; }

    /// <summary>
    /// The fraud detection decision produced by Voice ID, processed against the current session state and streamed audio of the speaker.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Decision")]
    public string? Decision { get; init; }

    /// <summary>
    /// The reason speaker was flagged by the fraud detection system. This is only be populated if fraud detection Decision is HIGH_RISK, and the following possible values: KNOWN_FRAUDSTER and VOICE_SPOOFING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Reasons")]
    public IReadOnlyList<string>? Reasons { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RiskDetails")]
    public FraudRiskDetails? RiskDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FraudDetectionResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FraudDetectionResultId.ValueEquals(other.FraudDetectionResultId)
            && AudioAggregationStartedAt.ValueEquals(other.AudioAggregationStartedAt)
            && AudioAggregationEndedAt.ValueEquals(other.AudioAggregationEndedAt)
            && Configuration.ValueEquals(other.Configuration)
            && Decision.ValueEquals(other.Decision)
            && Reasons.ValueEquals(other.Reasons)
            && RiskDetails.ValueEquals(other.RiskDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FraudDetectionResultId);
        hash.AddValue(AudioAggregationStartedAt);
        hash.AddValue(AudioAggregationEndedAt);
        hash.AddValue(Configuration);
        hash.AddValue(Decision);
        hash.AddValue(Reasons);
        hash.AddValue(RiskDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
