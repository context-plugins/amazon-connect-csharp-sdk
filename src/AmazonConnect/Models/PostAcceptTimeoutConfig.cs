using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record PostAcceptTimeoutConfig
{
    /// <summary>
    /// Duration in seconds for the countdown timer after the agent accepted the contact.
    /// </summary>
    [JsonPropertyName("DurationInSeconds")]
    public required int DurationInSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
