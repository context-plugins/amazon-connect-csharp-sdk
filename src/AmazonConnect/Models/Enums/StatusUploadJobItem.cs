using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The current status of the upload job.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUploadJobItem>))]
public sealed class StatusUploadJobItem : OpenStringEnum<StatusUploadJobItem>
{
    private StatusUploadJobItem(string value) : base(value)
    {
    }

    public static readonly StatusUploadJobItem Created = new("CREATED");

    public static readonly StatusUploadJobItem InProgress = new("IN_PROGRESS");

    public static readonly StatusUploadJobItem PartiallySucceeded = new("PARTIALLY_SUCCEEDED");

    public static readonly StatusUploadJobItem Succeeded = new("SUCCEEDED");

    public static readonly StatusUploadJobItem Failed = new("FAILED");

    public static readonly StatusUploadJobItem Stopped = new("STOPPED");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onInProgress,
        Func<TResult> onPartiallySucceeded,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onStopped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == InProgress => onInProgress(),
            _ when this == PartiallySucceeded => onPartiallySucceeded(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated,
        Action onInProgress,
        Action onPartiallySucceeded,
        Action onSucceeded,
        Action onFailed,
        Action onStopped,
        Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == InProgress) onInProgress();
        else if (this == PartiallySucceeded) onPartiallySucceeded();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
