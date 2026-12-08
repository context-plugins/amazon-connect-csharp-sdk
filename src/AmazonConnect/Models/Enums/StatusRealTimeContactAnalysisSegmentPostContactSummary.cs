using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Whether the summary was successfully COMPLETED or FAILED to be generated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusRealTimeContactAnalysisSegmentPostContactSummary>))]
public sealed class StatusRealTimeContactAnalysisSegmentPostContactSummary : OpenStringEnum<StatusRealTimeContactAnalysisSegmentPostContactSummary>
{
    private StatusRealTimeContactAnalysisSegmentPostContactSummary(string value) : base(value)
    {
    }

    public static readonly StatusRealTimeContactAnalysisSegmentPostContactSummary Failed = new("FAILED");

    public static readonly StatusRealTimeContactAnalysisSegmentPostContactSummary Completed = new("COMPLETED");

    public TResult Match<TResult>(Func<TResult> onFailed, Func<TResult> onCompleted, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Failed => onFailed(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailed, Action onCompleted, Action<string> otherwise)
    {
        if (this == Failed) onFailed();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
