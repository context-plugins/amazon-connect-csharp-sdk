using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The operator used to compare an attribute against a list of values.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonOperator>))]
public sealed class ComparisonOperator : OpenStringEnum<ComparisonOperator>
{
    private ComparisonOperator(string value) : base(value)
    {
    }

    public static readonly ComparisonOperator Inclusive = new("INCLUSIVE");

    public static readonly ComparisonOperator Exclusive = new("EXCLUSIVE");

    public static readonly ComparisonOperator Contains = new("CONTAINS");

    public static readonly ComparisonOperator BeginsWith = new("BEGINS_WITH");

    public static readonly ComparisonOperator EndsWith = new("ENDS_WITH");

    public static readonly ComparisonOperator GreaterThan = new("GREATER_THAN");

    public static readonly ComparisonOperator LessThan = new("LESS_THAN");

    public static readonly ComparisonOperator GreaterThanOrEqual = new("GREATER_THAN_OR_EQUAL");

    public static readonly ComparisonOperator LessThanOrEqual = new("LESS_THAN_OR_EQUAL");

    public static readonly ComparisonOperator Equal = new("EQUAL");

    public static readonly ComparisonOperator Before = new("BEFORE");

    public static readonly ComparisonOperator After = new("AFTER");

    public static readonly ComparisonOperator On = new("ON");

    public static readonly ComparisonOperator Between = new("BETWEEN");

    public static readonly ComparisonOperator NotBetween = new("NOT_BETWEEN");

    public TResult Match<TResult>(Func<TResult> onInclusive,
        Func<TResult> onExclusive,
        Func<TResult> onContains,
        Func<TResult> onBeginsWith,
        Func<TResult> onEndsWith,
        Func<TResult> onGreaterThan,
        Func<TResult> onLessThan,
        Func<TResult> onGreaterThanOrEqual,
        Func<TResult> onLessThanOrEqual,
        Func<TResult> onEqual,
        Func<TResult> onBefore,
        Func<TResult> onAfter,
        Func<TResult> onOn,
        Func<TResult> onBetween,
        Func<TResult> onNotBetween,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Inclusive => onInclusive(),
            _ when this == Exclusive => onExclusive(),
            _ when this == Contains => onContains(),
            _ when this == BeginsWith => onBeginsWith(),
            _ when this == EndsWith => onEndsWith(),
            _ when this == GreaterThan => onGreaterThan(),
            _ when this == LessThan => onLessThan(),
            _ when this == GreaterThanOrEqual => onGreaterThanOrEqual(),
            _ when this == LessThanOrEqual => onLessThanOrEqual(),
            _ when this == Equal => onEqual(),
            _ when this == Before => onBefore(),
            _ when this == After => onAfter(),
            _ when this == On => onOn(),
            _ when this == Between => onBetween(),
            _ when this == NotBetween => onNotBetween(),
            _ => otherwise(Value)
        };

    public void Match(Action onInclusive,
        Action onExclusive,
        Action onContains,
        Action onBeginsWith,
        Action onEndsWith,
        Action onGreaterThan,
        Action onLessThan,
        Action onGreaterThanOrEqual,
        Action onLessThanOrEqual,
        Action onEqual,
        Action onBefore,
        Action onAfter,
        Action onOn,
        Action onBetween,
        Action onNotBetween,
        Action<string> otherwise)
    {
        if (this == Inclusive) onInclusive();
        else if (this == Exclusive) onExclusive();
        else if (this == Contains) onContains();
        else if (this == BeginsWith) onBeginsWith();
        else if (this == EndsWith) onEndsWith();
        else if (this == GreaterThan) onGreaterThan();
        else if (this == LessThan) onLessThan();
        else if (this == GreaterThanOrEqual) onGreaterThanOrEqual();
        else if (this == LessThanOrEqual) onLessThanOrEqual();
        else if (this == Equal) onEqual();
        else if (this == Before) onBefore();
        else if (this == After) onAfter();
        else if (this == On) onOn();
        else if (this == Between) onBetween();
        else if (this == NotBetween) onNotBetween();
        else otherwise(Value);
    }
}
