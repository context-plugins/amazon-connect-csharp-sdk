using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Datetime property comparison type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonTypeDateTimeCondition>))]
public sealed class ComparisonTypeDateTimeCondition : OpenStringEnum<ComparisonTypeDateTimeCondition>
{
    private ComparisonTypeDateTimeCondition(string value) : base(value)
    {
    }

    public static readonly ComparisonTypeDateTimeCondition GreaterThan = new("GREATER_THAN");

    public static readonly ComparisonTypeDateTimeCondition LessThan = new("LESS_THAN");

    public static readonly ComparisonTypeDateTimeCondition GreaterThanOrEqualTo = new("GREATER_THAN_OR_EQUAL_TO");

    public static readonly ComparisonTypeDateTimeCondition LessThanOrEqualTo = new("LESS_THAN_OR_EQUAL_TO");

    public static readonly ComparisonTypeDateTimeCondition EqualTo = new("EQUAL_TO");

    public static readonly ComparisonTypeDateTimeCondition Range = new("RANGE");

    public TResult Match<TResult>(Func<TResult> onGreaterThan,
        Func<TResult> onLessThan,
        Func<TResult> onGreaterThanOrEqualTo,
        Func<TResult> onLessThanOrEqualTo,
        Func<TResult> onEqualTo,
        Func<TResult> onRange,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GreaterThan => onGreaterThan(),
            _ when this == LessThan => onLessThan(),
            _ when this == GreaterThanOrEqualTo => onGreaterThanOrEqualTo(),
            _ when this == LessThanOrEqualTo => onLessThanOrEqualTo(),
            _ when this == EqualTo => onEqualTo(),
            _ when this == Range => onRange(),
            _ => otherwise(Value)
        };

    public void Match(Action onGreaterThan,
        Action onLessThan,
        Action onGreaterThanOrEqualTo,
        Action onLessThanOrEqualTo,
        Action onEqualTo,
        Action onRange,
        Action<string> otherwise)
    {
        if (this == GreaterThan) onGreaterThan();
        else if (this == LessThan) onLessThan();
        else if (this == GreaterThanOrEqualTo) onGreaterThanOrEqualTo();
        else if (this == LessThanOrEqualTo) onLessThanOrEqualTo();
        else if (this == EqualTo) onEqualTo();
        else if (this == Range) onRange();
        else otherwise(Value);
    }
}
