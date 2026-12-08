using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The condition for this automation rule.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConditionMultiSelectQuestionRuleCategoryAutomation>))]
public sealed class ConditionMultiSelectQuestionRuleCategoryAutomation : OpenStringEnum<ConditionMultiSelectQuestionRuleCategoryAutomation>
{
    private ConditionMultiSelectQuestionRuleCategoryAutomation(string value) : base(value)
    {
    }

    public static readonly ConditionMultiSelectQuestionRuleCategoryAutomation Present = new("PRESENT");

    public static readonly ConditionMultiSelectQuestionRuleCategoryAutomation NotPresent = new("NOT_PRESENT");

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
