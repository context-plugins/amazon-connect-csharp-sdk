using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Boolean property comparison type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonTypeBooleanCondition>))]
public sealed class ComparisonTypeBooleanCondition : OpenStringEnum<ComparisonTypeBooleanCondition>
{
    private ComparisonTypeBooleanCondition(string value) : base(value)
    {
    }

    public static readonly ComparisonTypeBooleanCondition IsTrue = new("IS_TRUE");

    public static readonly ComparisonTypeBooleanCondition IsFalse = new("IS_FALSE");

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
