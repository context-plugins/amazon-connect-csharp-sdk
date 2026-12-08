using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The comparison operator. Valid values: LESSER (less than) | LESSER_OR_EQUAL (less than or equal to) | GREATER (greater than) | GREATER_OR_EQUAL (greater than or equal to).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonEnum>))]
public sealed class ComparisonEnum : OpenStringEnum<ComparisonEnum>
{
    private ComparisonEnum(string value) : base(value)
    {
    }

    public static readonly ComparisonEnum Lesser = new("LESSER");

    public static readonly ComparisonEnum LesserOrEqual = new("LESSER_OR_EQUAL");

    public static readonly ComparisonEnum Greater = new("GREATER");

    public static readonly ComparisonEnum GreaterOrEqual = new("GREATER_OR_EQUAL");

    public TResult Match<TResult>(Func<TResult> onLesser,
        Func<TResult> onLesserOrEqual,
        Func<TResult> onGreater,
        Func<TResult> onGreaterOrEqual,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Lesser => onLesser(),
            _ when this == LesserOrEqual => onLesserOrEqual(),
            _ when this == Greater => onGreater(),
            _ when this == GreaterOrEqual => onGreaterOrEqual(),
            _ => otherwise(Value)
        };

    public void Match(Action onLesser,
        Action onLesserOrEqual,
        Action onGreater,
        Action onGreaterOrEqual,
        Action<string> otherwise)
    {
        if (this == Lesser) onLesser();
        else if (this == LesserOrEqual) onLesserOrEqual();
        else if (this == Greater) onGreater();
        else if (this == GreaterOrEqual) onGreaterOrEqual();
        else otherwise(Value);
    }
}
