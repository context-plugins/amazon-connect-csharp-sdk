using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record KnownFraudsterRisk
{
    /// <summary>
    /// The score indicating the likelihood the speaker is a known fraudster.
    /// </summary>
    [JsonPropertyName("RiskScore")]
    public required int RiskScore { get; init; }

    /// <summary>
    /// The identifier of the fraudster that is the closest match to the speaker. If there are no fraudsters registered in a given domain, or if there are no fraudsters with a non-zero RiskScore, this value is null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GeneratedFraudsterId")]
    public string? GeneratedFraudsterId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
