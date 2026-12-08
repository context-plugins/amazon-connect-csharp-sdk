using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record RealTimeContactAnalysisCharacterInterval
{
    /// <summary>
    /// The beginning of the character interval.
    /// </summary>
    [JsonPropertyName("BeginOffsetChar")]
    public required int BeginOffsetChar { get; init; }

    /// <summary>
    /// The end of the character interval.
    /// </summary>
    [JsonPropertyName("EndOffsetChar")]
    public required int EndOffsetChar { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
