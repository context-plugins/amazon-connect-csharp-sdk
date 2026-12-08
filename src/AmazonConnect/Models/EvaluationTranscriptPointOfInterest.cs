using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationTranscriptPointOfInterest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MillisecondOffsets")]
    public EvaluationSuggestedAnswerTranscriptMillisecondOffsets? MillisecondOffsets { get; init; }

    /// <summary>
    /// Segment of transcript.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TranscriptSegment")]
    public string? TranscriptSegment { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
