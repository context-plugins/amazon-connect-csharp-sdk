using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record AbandonmentRatePacingConfig
{
    [JsonPropertyName("targetRate")]
    public required double TargetRate { get; init; }

    /// <summary>
    /// Event from which connectionThresholdSeconds is measured.
    /// </summary>
    [JsonPropertyName("connectionStartPoint")]
    public required string ConnectionStartPoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Seconds after connectionStartPoint before a contact counts as abandoned.
    /// </summary>
    [JsonPropertyName("connectionThresholdSeconds")]
    public required int ConnectionThresholdSeconds { get; init; }

    /// <summary>
    /// Rolling window over which abandonmentRate is computed.
    /// </summary>
    [JsonPropertyName("evaluationWindow")]
    public required string EvaluationWindow
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
