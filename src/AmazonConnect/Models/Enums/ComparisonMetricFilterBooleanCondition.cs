using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The comparison operator. Valid values: IS_TRUE (matches when the field is true) | IS_FALSE (matches when the field is false).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonMetricFilterBooleanCondition>))]
public sealed class ComparisonMetricFilterBooleanCondition : OpenStringEnum<ComparisonMetricFilterBooleanCondition>
{
    private ComparisonMetricFilterBooleanCondition(string value) : base(value)
    {
    }

    public static readonly ComparisonMetricFilterBooleanCondition IsTrue = new("IS_TRUE");

    public static readonly ComparisonMetricFilterBooleanCondition IsFalse = new("IS_FALSE");

    public TResult Match<TResult>(Func<TResult> onIsTrue, Func<TResult> onIsFalse, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IsTrue => onIsTrue(),
            _ when this == IsFalse => onIsFalse(),
            _ => otherwise(Value)
        };

    public void Match(Action onIsTrue, Action onIsFalse, Action<string> otherwise)
    {
        if (this == IsTrue) onIsTrue();
        else if (this == IsFalse) onIsFalse();
        else otherwise(Value);
    }
}
