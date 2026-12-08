using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The comparison type for the condition.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonTypeContactEvaluationAttributeCondition>))]
public sealed class ComparisonTypeContactEvaluationAttributeCondition : OpenStringEnum<ComparisonTypeContactEvaluationAttributeCondition>
{
    private ComparisonTypeContactEvaluationAttributeCondition(string value) : base(value)
    {
    }

    public static readonly ComparisonTypeContactEvaluationAttributeCondition Exact = new("EXACT");

    public TResult Match<TResult>(Func<TResult> onExact, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Exact => onExact(),
            _ => otherwise(Value)
        };

    public void Match(Action onExact, Action<string> otherwise)
    {
        if (this == Exact) onExact();
        else otherwise(Value);
    }
}
