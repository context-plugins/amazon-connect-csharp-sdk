using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusInitiated>))]
public sealed class StatusInitiated : OpenStringEnum<StatusInitiated>
{
    private StatusInitiated(string value) : base(value)
    {
    }

    public static readonly StatusInitiated Initiated = new("INITIATED");

    public static readonly StatusInitiated Passed = new("PASSED");

    public static readonly StatusInitiated Failed = new("FAILED");

    public static readonly StatusInitiated InProgress = new("IN_PROGRESS");

    public static readonly StatusInitiated Stopped = new("STOPPED");

    public TResult Match<TResult>(Func<TResult> onInitiated,
        Func<TResult> onPassed,
        Func<TResult> onFailed,
        Func<TResult> onInProgress,
        Func<TResult> onStopped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initiated => onInitiated(),
            _ when this == Passed => onPassed(),
            _ when this == Failed => onFailed(),
            _ when this == InProgress => onInProgress(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitiated,
        Action onPassed,
        Action onFailed,
        Action onInProgress,
        Action onStopped,
        Action<string> otherwise)
    {
        if (this == Initiated) onInitiated();
        else if (this == Passed) onPassed();
        else if (this == Failed) onFailed();
        else if (this == InProgress) onInProgress();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
