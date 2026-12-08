using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Status of real-time contact analysis.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusListRealtimeContactAnalysisSegmentsV2Response>))]
public sealed class StatusListRealtimeContactAnalysisSegmentsV2Response : OpenStringEnum<StatusListRealtimeContactAnalysisSegmentsV2Response>
{
    private StatusListRealtimeContactAnalysisSegmentsV2Response(string value) : base(value)
    {
    }

    public static readonly StatusListRealtimeContactAnalysisSegmentsV2Response InProgress = new("IN_PROGRESS");

    public static readonly StatusListRealtimeContactAnalysisSegmentsV2Response Failed = new("FAILED");

    public static readonly StatusListRealtimeContactAnalysisSegmentsV2Response Completed = new("COMPLETED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onFailed,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Failed => onFailed(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onFailed, Action onCompleted, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Failed) onFailed();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
