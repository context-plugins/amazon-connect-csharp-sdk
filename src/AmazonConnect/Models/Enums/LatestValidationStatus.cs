using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The status of the most recent validation run for this evaluation form. Valid values: IN_PROGRESS, COMPLETED, FAILED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LatestValidationStatus>))]
public sealed class LatestValidationStatus : OpenStringEnum<LatestValidationStatus>
{
    private LatestValidationStatus(string value) : base(value)
    {
    }

    public static readonly LatestValidationStatus InProgress = new("IN_PROGRESS");

    public static readonly LatestValidationStatus Completed = new("COMPLETED");

    public static readonly LatestValidationStatus Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onCompleted, Action onFailed, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
