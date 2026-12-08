using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The status of the contact auto-evaluation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutoEvaluationStatus>))]
public sealed class AutoEvaluationStatus : OpenStringEnum<AutoEvaluationStatus>
{
    private AutoEvaluationStatus(string value) : base(value)
    {
    }

    public static readonly AutoEvaluationStatus InProgress = new("IN_PROGRESS");

    public static readonly AutoEvaluationStatus Failed = new("FAILED");

    public static readonly AutoEvaluationStatus Succeeded = new("SUCCEEDED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onFailed,
        Func<TResult> onSucceeded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Failed => onFailed(),
            _ when this == Succeeded => onSucceeded(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onFailed, Action onSucceeded, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Failed) onFailed();
        else if (this == Succeeded) onSucceeded();
        else otherwise(Value);
    }
}
