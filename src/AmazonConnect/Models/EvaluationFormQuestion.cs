using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record EvaluationFormQuestion
{
    /// <summary>
    /// The title of the question.
    /// </summary>
    [JsonPropertyName("Title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The instructions of the section.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Instructions")]
    public string? Instructions { get; init; }

    /// <summary>
    /// The identifier of the question. An identifier must be unique within the evaluation form.
    /// </summary>
    [JsonPropertyName("RefId")]
    public required string RefId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The flag to enable not applicable answers to the question.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotApplicableEnabled")]
    public bool? NotApplicableEnabled { get; init; }

    /// <summary>
    /// The type of the question.
    /// </summary>
    [JsonPropertyName("QuestionType")]
    public required QuestionType QuestionType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuestionTypeProperties")]
    public EvaluationFormQuestionTypeProperties? QuestionTypeProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enablement")]
    public EvaluationFormItemEnablementConfiguration? Enablement { get; init; }

    /// <summary>
    /// The scoring weight of the section.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Weight")]
    public double? Weight { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoringConfiguration")]
    public EvaluationFormQuestionScoringConfiguration? ScoringConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricConfiguration")]
    public EvaluationFormMetricConfiguration? MetricConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
