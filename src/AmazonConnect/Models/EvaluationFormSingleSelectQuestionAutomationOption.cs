using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record EvaluationFormSingleSelectQuestionAutomationOption
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleCategory")]
    public SingleSelectQuestionRuleCategoryAutomation? RuleCategory { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
