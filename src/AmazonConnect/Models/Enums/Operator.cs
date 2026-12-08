using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The operator of the threshold.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Operator>))]
public sealed class Operator : OpenStringEnum<Operator>
{
    private Operator(string value) : base(value)
    {
    }

    public static readonly Operator EqualTo = new("EQUAL_TO");

    public static readonly Operator GreaterThan = new("GREATER_THAN");

    public static readonly Operator LessThan = new("LESS_THAN");

    public static readonly Operator NotEqualTo = new("NOT_EQUAL_TO");

    public TResult Match<TResult>(Func<TResult> onEqualTo,
        Func<TResult> onGreaterThan,
        Func<TResult> onLessThan,
        Func<TResult> onNotEqualTo,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EqualTo => onEqualTo(),
            _ when this == GreaterThan => onGreaterThan(),
            _ when this == LessThan => onLessThan(),
            _ when this == NotEqualTo => onNotEqualTo(),
            _ => otherwise(Value)
        };

    public void Match(Action onEqualTo,
        Action onGreaterThan,
        Action onLessThan,
        Action onNotEqualTo,
        Action<string> otherwise)
    {
        if (this == EqualTo) onEqualTo();
        else if (this == GreaterThan) onGreaterThan();
        else if (this == LessThan) onLessThan();
        else if (this == NotEqualTo) onNotEqualTo();
        else otherwise(Value);
    }
}
