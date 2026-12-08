using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of comparison to be made when evaluating the number condition.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonTypeNumberCondition>))]
public sealed class ComparisonTypeNumberCondition : OpenStringEnum<ComparisonTypeNumberCondition>
{
    private ComparisonTypeNumberCondition(string value) : base(value)
    {
    }

    public static readonly ComparisonTypeNumberCondition GreaterOrEqual = new("GREATER_OR_EQUAL");

    public static readonly ComparisonTypeNumberCondition Greater = new("GREATER");

    public static readonly ComparisonTypeNumberCondition LesserOrEqual = new("LESSER_OR_EQUAL");

    public static readonly ComparisonTypeNumberCondition Lesser = new("LESSER");

    public static readonly ComparisonTypeNumberCondition Equal = new("EQUAL");

    public static readonly ComparisonTypeNumberCondition NotEqual = new("NOT_EQUAL");

    public static readonly ComparisonTypeNumberCondition Range = new("RANGE");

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
