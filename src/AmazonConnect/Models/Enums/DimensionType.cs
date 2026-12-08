using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The action to filter with.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DimensionType>))]
public sealed class DimensionType : OpenStringEnum<DimensionType>
{
    private DimensionType(string value) : base(value)
    {
    }

    public static readonly DimensionType Inclusive = new("INCLUSIVE");

    public static readonly DimensionType Exclusive = new("EXCLUSIVE");

    public static readonly DimensionType Contains = new("CONTAINS");

    public static readonly DimensionType BeginsWith = new("BEGINS_WITH");

    public static readonly DimensionType EndsWith = new("ENDS_WITH");

    public static readonly DimensionType Before = new("BEFORE");

    public static readonly DimensionType After = new("AFTER");

    public static readonly DimensionType Between = new("BETWEEN");

    public static readonly DimensionType NotBetween = new("NOT_BETWEEN");

    public static readonly DimensionType On = new("ON");

    public static readonly DimensionType GreaterThan = new("GREATER_THAN");

    public static readonly DimensionType LessThan = new("LESS_THAN");

    public static readonly DimensionType GreaterThanOrEqual = new("GREATER_THAN_OR_EQUAL");

    public static readonly DimensionType LessThanOrEqual = new("LESS_THAN_OR_EQUAL");

    public static readonly DimensionType Equal = new("EQUAL");

    public TResult Match<TResult>(Func<TResult> onInclusive,
        Func<TResult> onExclusive,
        Func<TResult> onContains,
        Func<TResult> onBeginsWith,
        Func<TResult> onEndsWith,
        Func<TResult> onBefore,
        Func<TResult> onAfter,
        Func<TResult> onBetween,
        Func<TResult> onNotBetween,
        Func<TResult> onOn,
        Func<TResult> onGreaterThan,
        Func<TResult> onLessThan,
        Func<TResult> onGreaterThanOrEqual,
        Func<TResult> onLessThanOrEqual,
        Func<TResult> onEqual,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Inclusive => onInclusive(),
            _ when this == Exclusive => onExclusive(),
            _ when this == Contains => onContains(),
            _ when this == BeginsWith => onBeginsWith(),
            _ when this == EndsWith => onEndsWith(),
            _ when this == Before => onBefore(),
            _ when this == After => onAfter(),
            _ when this == Between => onBetween(),
            _ when this == NotBetween => onNotBetween(),
            _ when this == On => onOn(),
            _ when this == GreaterThan => onGreaterThan(),
            _ when this == LessThan => onLessThan(),
            _ when this == GreaterThanOrEqual => onGreaterThanOrEqual(),
            _ when this == LessThanOrEqual => onLessThanOrEqual(),
            _ when this == Equal => onEqual(),
            _ => otherwise(Value)
        };

    public void Match(Action onInclusive,
        Action onExclusive,
        Action onContains,
        Action onBeginsWith,
        Action onEndsWith,
        Action onBefore,
        Action onAfter,
        Action onBetween,
        Action onNotBetween,
        Action onOn,
        Action onGreaterThan,
        Action onLessThan,
        Action onGreaterThanOrEqual,
        Action onLessThanOrEqual,
        Action onEqual,
        Action<string> otherwise)
    {
        if (this == Inclusive) onInclusive();
        else if (this == Exclusive) onExclusive();
        else if (this == Contains) onContains();
        else if (this == BeginsWith) onBeginsWith();
        else if (this == EndsWith) onEndsWith();
        else if (this == Before) onBefore();
        else if (this == After) onAfter();
        else if (this == Between) onBetween();
        else if (this == NotBetween) onNotBetween();
        else if (this == On) onOn();
        else if (this == GreaterThan) onGreaterThan();
        else if (this == LessThan) onLessThan();
        else if (this == GreaterThanOrEqual) onGreaterThanOrEqual();
        else if (this == LessThanOrEqual) onLessThanOrEqual();
        else if (this == Equal) onEqual();
        else otherwise(Value);
    }
}
