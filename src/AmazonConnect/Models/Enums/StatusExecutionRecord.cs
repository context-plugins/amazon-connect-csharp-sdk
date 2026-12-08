using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The status of the action execution.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusExecutionRecord>))]
public sealed class StatusExecutionRecord : OpenStringEnum<StatusExecutionRecord>
{
    private StatusExecutionRecord(string value) : base(value)
    {
    }

    public static readonly StatusExecutionRecord Passed = new("PASSED");

    public static readonly StatusExecutionRecord Failed = new("FAILED");

    public static readonly StatusExecutionRecord InProgress = new("IN_PROGRESS");

    public static readonly StatusExecutionRecord Stopped = new("STOPPED");

    public TResult Match<TResult>(Func<TResult> onPassed,
        Func<TResult> onFailed,
        Func<TResult> onInProgress,
        Func<TResult> onStopped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Passed => onPassed(),
            _ when this == Failed => onFailed(),
            _ when this == InProgress => onInProgress(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onPassed, Action onFailed, Action onInProgress, Action onStopped, Action<string> otherwise)
    {
        if (this == Passed) onPassed();
        else if (this == Failed) onFailed();
        else if (this == InProgress) onInProgress();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
