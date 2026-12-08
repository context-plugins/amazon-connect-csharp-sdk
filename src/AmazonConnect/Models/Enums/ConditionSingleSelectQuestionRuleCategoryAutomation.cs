using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The condition to apply for the automation option. If the condition is PRESENT, then the option is applied when the contact data includes the category. Similarly, if the condition is NOT_PRESENT, then the option is applied when the contact data does not include the category.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConditionSingleSelectQuestionRuleCategoryAutomation>))]
public sealed class ConditionSingleSelectQuestionRuleCategoryAutomation : OpenStringEnum<ConditionSingleSelectQuestionRuleCategoryAutomation>
{
    private ConditionSingleSelectQuestionRuleCategoryAutomation(string value) : base(value)
    {
    }

    public static readonly ConditionSingleSelectQuestionRuleCategoryAutomation Present = new("PRESENT");

    public static readonly ConditionSingleSelectQuestionRuleCategoryAutomation NotPresent = new("NOT_PRESENT");

    public TResult Match<TResult>(Func<TResult> onPresent,
        Func<TResult> onNotPresent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Present => onPresent(),
            _ when this == NotPresent => onNotPresent(),
            _ => otherwise(Value)
        };

    public void Match(Action onPresent, Action onNotPresent, Action<string> otherwise)
    {
        if (this == Present) onPresent();
        else if (this == NotPresent) onNotPresent();
        else otherwise(Value);
    }
}
