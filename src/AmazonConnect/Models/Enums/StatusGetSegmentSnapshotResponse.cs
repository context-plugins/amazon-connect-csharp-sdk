using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The status of the asynchronous job for exporting the segment snapshot.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetSegmentSnapshotResponse>))]
public sealed class StatusGetSegmentSnapshotResponse : OpenStringEnum<StatusGetSegmentSnapshotResponse>
{
    private StatusGetSegmentSnapshotResponse(string value) : base(value)
    {
    }

    public static readonly StatusGetSegmentSnapshotResponse Completed = new("COMPLETED");

    public static readonly StatusGetSegmentSnapshotResponse InProgress = new("IN_PROGRESS");

    public static readonly StatusGetSegmentSnapshotResponse Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onCompleted,
        Func<TResult> onInProgress,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Completed => onCompleted(),
            _ when this == InProgress => onInProgress(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompleted, Action onInProgress, Action onFailed, Action<string> otherwise)
    {
        if (this == Completed) onCompleted();
        else if (this == InProgress) onInProgress();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
