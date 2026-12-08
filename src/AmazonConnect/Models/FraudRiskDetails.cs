using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record FraudRiskDetails
{
    [JsonPropertyName("KnownFraudsterRisk")]
    public required KnownFraudsterRisk KnownFraudsterRisk
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("VoiceSpoofingRisk")]
    public required VoiceSpoofingRisk VoiceSpoofingRisk
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
