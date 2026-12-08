using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record EvaluationQuestionAnswerAnalysisDetails
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GenAI")]
    public EvaluationGenAiAnswerAnalysisDetails? GenAi { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactLens")]
    public EvaluationContactLensAnswerAnalysisDetails? ContactLens { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
