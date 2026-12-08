using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationFormNumericQuestionOption
{
    /// <summary>
    /// The minimum answer value of the range option.
    /// </summary>
    [JsonPropertyName("MinValue")]
    public required int MinValue { get; init; }

    /// <summary>
    /// The maximum answer value of the range option.
    /// </summary>
    [JsonPropertyName("MaxValue")]
    public required int MaxValue { get; init; }

    /// <summary>
    /// The score assigned to answer values within the range option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Score")]
    public int? Score { get; init; }

    /// <summary>
    /// The flag to mark the option as automatic fail. If an automatic fail answer is provided, the overall evaluation gets a score of 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutomaticFail")]
    public bool? AutomaticFail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutomaticFailConfiguration")]
    public AutomaticFailConfiguration? AutomaticFailConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointsConfiguration")]
    public QuestionOptionPointsConfiguration? PointsConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
