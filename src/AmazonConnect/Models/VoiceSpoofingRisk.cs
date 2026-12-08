using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record VoiceSpoofingRisk
{
    /// <summary>
    /// The score indicating the likelihood of speaker’s voice being spoofed.
    /// </summary>
    [JsonPropertyName("RiskScore")]
    public required int RiskScore { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
