using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record PointOfInterest
{
    /// <summary>
    /// The beginning offset (in milliseconds) where the match was detected.
    /// </summary>
    [JsonPropertyName("BeginOffsetMillis")]
    public required int BeginOffsetMillis { get; init; }

    /// <summary>
    /// The ending offset (in milliseconds) where the match was detected.
    /// </summary>
    [JsonPropertyName("EndOffsetMillis")]
    public required int EndOffsetMillis { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
