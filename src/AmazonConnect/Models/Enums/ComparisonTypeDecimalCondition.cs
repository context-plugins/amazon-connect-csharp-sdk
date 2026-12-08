using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of comparison to be made when evaluating the decimal condition.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonTypeDecimalCondition>))]
public sealed class ComparisonTypeDecimalCondition : OpenStringEnum<ComparisonTypeDecimalCondition>
{
    private ComparisonTypeDecimalCondition(string value) : base(value)
    {
    }

    public static readonly ComparisonTypeDecimalCondition GreaterOrEqual = new("GREATER_OR_EQUAL");

    public static readonly ComparisonTypeDecimalCondition Greater = new("GREATER");

    public static readonly ComparisonTypeDecimalCondition LesserOrEqual = new("LESSER_OR_EQUAL");

    public static readonly ComparisonTypeDecimalCondition Lesser = new("LESSER");

    public static readonly ComparisonTypeDecimalCondition Equal = new("EQUAL");

    public static readonly ComparisonTypeDecimalCondition NotEqual = new("NOT_EQUAL");

    public static readonly ComparisonTypeDecimalCondition Range = new("RANGE");

    public TResult Match<TResult>(Func<TResult> onGreaterOrEqual,
        Func<TResult> onGreater,
        Func<TResult> onLesserOrEqual,
        Func<TResult> onLesser,
        Func<TResult> onEqual,
        Func<TResult> onNotEqual,
        Func<TResult> onRange,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GreaterOrEqual => onGreaterOrEqual(),
            _ when this == Greater => onGreater(),
            _ when this == LesserOrEqual => onLesserOrEqual(),
            _ when this == Lesser => onLesser(),
            _ when this == Equal => onEqual(),
            _ when this == NotEqual => onNotEqual(),
            _ when this == Range => onRange(),
            _ => otherwise(Value)
        };

    public void Match(Action onGreaterOrEqual,
        Action onGreater,
        Action onLesserOrEqual,
        Action onLesser,
        Action onEqual,
        Action onNotEqual,
        Action onRange,
        Action<string> otherwise)
    {
        if (this == GreaterOrEqual) onGreaterOrEqual();
        else if (this == Greater) onGreater();
        else if (this == LesserOrEqual) onLesserOrEqual();
        else if (this == Lesser) onLesser();
        else if (this == Equal) onEqual();
        else if (this == NotEqual) onNotEqual();
        else if (this == Range) onRange();
        else otherwise(Value);
    }
}
