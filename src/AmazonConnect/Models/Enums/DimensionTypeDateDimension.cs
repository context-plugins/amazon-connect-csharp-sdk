using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The action to segment with.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DimensionTypeDateDimension>))]
public sealed class DimensionTypeDateDimension : OpenStringEnum<DimensionTypeDateDimension>
{
    private DimensionTypeDateDimension(string value) : base(value)
    {
    }

    public static readonly DimensionTypeDateDimension Before = new("BEFORE");

    public static readonly DimensionTypeDateDimension After = new("AFTER");

    public static readonly DimensionTypeDateDimension Between = new("BETWEEN");

    public static readonly DimensionTypeDateDimension NotBetween = new("NOT_BETWEEN");

    public static readonly DimensionTypeDateDimension On = new("ON");

    public TResult Match<TResult>(Func<TResult> onBefore,
        Func<TResult> onAfter,
        Func<TResult> onBetween,
        Func<TResult> onNotBetween,
        Func<TResult> onOn,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Before => onBefore(),
            _ when this == After => onAfter(),
            _ when this == Between => onBetween(),
            _ when this == NotBetween => onNotBetween(),
            _ when this == On => onOn(),
            _ => otherwise(Value)
        };

    public void Match(Action onBefore,
        Action onAfter,
        Action onBetween,
        Action onNotBetween,
        Action onOn,
        Action<string> otherwise)
    {
        if (this == Before) onBefore();
        else if (this == After) onAfter();
        else if (this == Between) onBetween();
        else if (this == NotBetween) onNotBetween();
        else if (this == On) onOn();
        else otherwise(Value);
    }
}
