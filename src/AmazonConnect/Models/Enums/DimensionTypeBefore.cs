using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The action to segment with.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DimensionTypeBefore>))]
public sealed class DimensionTypeBefore : OpenStringEnum<DimensionTypeBefore>
{
    private DimensionTypeBefore(string value) : base(value)
    {
    }

    public static readonly DimensionTypeBefore Inclusive = new("INCLUSIVE");

    public static readonly DimensionTypeBefore Exclusive = new("EXCLUSIVE");

    public static readonly DimensionTypeBefore Contains = new("CONTAINS");

    public static readonly DimensionTypeBefore BeginsWith = new("BEGINS_WITH");

    public static readonly DimensionTypeBefore EndsWith = new("ENDS_WITH");

    public static readonly DimensionTypeBefore Before = new("BEFORE");

    public static readonly DimensionTypeBefore After = new("AFTER");

    public static readonly DimensionTypeBefore Between = new("BETWEEN");

    public static readonly DimensionTypeBefore NotBetween = new("NOT_BETWEEN");

    public static readonly DimensionTypeBefore On = new("ON");

    public static readonly DimensionTypeBefore GreaterThan = new("GREATER_THAN");

    public static readonly DimensionTypeBefore LessThan = new("LESS_THAN");

    public static readonly DimensionTypeBefore GreaterThanOrEqual = new("GREATER_THAN_OR_EQUAL");

    public static readonly DimensionTypeBefore LessThanOrEqual = new("LESS_THAN_OR_EQUAL");

    public static readonly DimensionTypeBefore Equal = new("EQUAL");

    public static readonly DimensionTypeBefore ListContains = new("LIST_CONTAINS");

    public static readonly DimensionTypeBefore ListContainsAll = new("LIST_CONTAINS_ALL");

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
        Func<TResult> onListContains,
        Func<TResult> onListContainsAll,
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
            _ when this == ListContains => onListContains(),
            _ when this == ListContainsAll => onListContainsAll(),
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
        Action onListContains,
        Action onListContainsAll,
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
        else if (this == ListContains) onListContains();
        else if (this == ListContainsAll) onListContainsAll();
        else otherwise(Value);
    }
}
