using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Status of workflow execution.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonConnectServiceWorkflowsApi>))]
public sealed class StatusAmazonConnectServiceWorkflowsApi : OpenStringEnum<StatusAmazonConnectServiceWorkflowsApi>
{
    private StatusAmazonConnectServiceWorkflowsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonConnectServiceWorkflowsApi NotStarted = new("NOT_STARTED");

    public static readonly StatusAmazonConnectServiceWorkflowsApi InProgress = new("IN_PROGRESS");

    public static readonly StatusAmazonConnectServiceWorkflowsApi Complete = new("COMPLETE");

    public static readonly StatusAmazonConnectServiceWorkflowsApi Failed = new("FAILED");

    public static readonly StatusAmazonConnectServiceWorkflowsApi Split = new("SPLIT");

    public static readonly StatusAmazonConnectServiceWorkflowsApi Retry = new("RETRY");

    public static readonly StatusAmazonConnectServiceWorkflowsApi Cancelled = new("CANCELLED");

    public TResult Match<TResult>(Func<TResult> onNotStarted,
        Func<TResult> onInProgress,
        Func<TResult> onComplete,
        Func<TResult> onFailed,
        Func<TResult> onSplit,
        Func<TResult> onRetry,
        Func<TResult> onCancelled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotStarted => onNotStarted(),
            _ when this == InProgress => onInProgress(),
            _ when this == Complete => onComplete(),
            _ when this == Failed => onFailed(),
            _ when this == Split => onSplit(),
            _ when this == Retry => onRetry(),
            _ when this == Cancelled => onCancelled(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotStarted,
        Action onInProgress,
        Action onComplete,
        Action onFailed,
        Action onSplit,
        Action onRetry,
        Action onCancelled,
        Action<string> otherwise)
    {
        if (this == NotStarted) onNotStarted();
        else if (this == InProgress) onInProgress();
        else if (this == Complete) onComplete();
        else if (this == Failed) onFailed();
        else if (this == Split) onSplit();
        else if (this == Retry) onRetry();
        else if (this == Cancelled) onCancelled();
        else otherwise(Value);
    }
}
