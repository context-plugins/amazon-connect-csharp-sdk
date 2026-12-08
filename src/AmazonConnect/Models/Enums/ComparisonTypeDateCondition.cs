using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// An object to specify the hours of operation override date condition comparisonType.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonTypeDateCondition>))]
public sealed class ComparisonTypeDateCondition : OpenStringEnum<ComparisonTypeDateCondition>
{
    private ComparisonTypeDateCondition(string value) : base(value)
    {
    }

    public static readonly ComparisonTypeDateCondition GreaterThan = new("GREATER_THAN");

    public static readonly ComparisonTypeDateCondition LessThan = new("LESS_THAN");

    public static readonly ComparisonTypeDateCondition GreaterThanOrEqualTo = new("GREATER_THAN_OR_EQUAL_TO");

    public static readonly ComparisonTypeDateCondition LessThanOrEqualTo = new("LESS_THAN_OR_EQUAL_TO");

    public static readonly ComparisonTypeDateCondition EqualTo = new("EQUAL_TO");

    public TResult Match<TResult>(Func<TResult> onGreaterThan,
        Func<TResult> onLessThan,
        Func<TResult> onGreaterThanOrEqualTo,
        Func<TResult> onLessThanOrEqualTo,
        Func<TResult> onEqualTo,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GreaterThan => onGreaterThan(),
            _ when this == LessThan => onLessThan(),
            _ when this == GreaterThanOrEqualTo => onGreaterThanOrEqualTo(),
            _ when this == LessThanOrEqualTo => onLessThanOrEqualTo(),
            _ when this == EqualTo => onEqualTo(),
            _ => otherwise(Value)
        };

    public void Match(Action onGreaterThan,
        Action onLessThan,
        Action onGreaterThanOrEqualTo,
        Action onLessThanOrEqualTo,
        Action onEqualTo,
        Action<string> otherwise)
    {
        if (this == GreaterThan) onGreaterThan();
        else if (this == LessThan) onLessThan();
        else if (this == GreaterThanOrEqualTo) onGreaterThanOrEqualTo();
        else if (this == LessThanOrEqualTo) onLessThanOrEqualTo();
        else if (this == EqualTo) onEqualTo();
        else otherwise(Value);
    }
}
