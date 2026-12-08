using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record EvaluationSuggestedAnswer
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Value")]
    public EvaluationAnswerData? Value { get; init; }

    /// <summary>
    /// The status of the suggested answer. D
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusAmazonConnectServiceContactEvaluationsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Input")]
    public EvaluationQuestionInputDetails? Input { get; init; }

    /// <summary>
    /// Type of analysis used to provide suggested answer.
    /// </summary>
    [JsonPropertyName("AnalysisType")]
    public required AnalysisType AnalysisType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnalysisDetails")]
    public EvaluationQuestionAnswerAnalysisDetails? AnalysisDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
