using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationSuggestedAnswerTranscriptMillisecondOffsets
{
    /// <summary>
    /// Offset in milliseconds from the beginning of the transcript.
    /// </summary>
    [JsonPropertyName("BeginOffsetMillis")]
    public required int BeginOffsetMillis { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
