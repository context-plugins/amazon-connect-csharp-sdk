using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record RealTimeContactAnalysisTranscriptItemWithCharacterOffsets
{
    /// <summary>
    /// Transcript identifier. Matches the identifier from one of the TranscriptSegments.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CharacterOffsets")]
    public RealTimeContactAnalysisCharacterInterval? CharacterOffsets { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
