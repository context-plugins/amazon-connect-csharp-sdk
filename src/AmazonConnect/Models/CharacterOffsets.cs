using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CharacterOffsets
{
    /// <summary>
    /// The beginning of the issue.
    /// </summary>
    [JsonPropertyName("BeginOffsetChar")]
    public required int BeginOffsetChar { get; init; }

    /// <summary>
    /// The end of the issue.
    /// </summary>
    [JsonPropertyName("EndOffsetChar")]
    public required int EndOffsetChar { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
