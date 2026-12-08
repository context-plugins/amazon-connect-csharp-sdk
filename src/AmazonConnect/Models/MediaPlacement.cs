using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record MediaPlacement
{
    /// <summary>
    /// The audio host URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AudioHostUrl")]
    public string? AudioHostUrl { get; init; }

    /// <summary>
    /// The audio fallback URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AudioFallbackUrl")]
    public string? AudioFallbackUrl { get; init; }

    /// <summary>
    /// The signaling URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SignalingUrl")]
    public string? SignalingUrl { get; init; }

    /// <summary>
    /// The turn control URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TurnControlUrl")]
    public string? TurnControlUrl { get; init; }

    /// <summary>
    /// The event ingestion URL to which you send client meeting events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventIngestionUrl")]
    public string? EventIngestionUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
