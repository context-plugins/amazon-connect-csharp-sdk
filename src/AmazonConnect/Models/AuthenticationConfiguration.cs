using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record AuthenticationConfiguration
{
    /// <summary>
    /// The minimum threshold needed to successfully authenticate a speaker.
    /// </summary>
    [JsonPropertyName("AcceptanceThreshold")]
    public required int AcceptanceThreshold { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
