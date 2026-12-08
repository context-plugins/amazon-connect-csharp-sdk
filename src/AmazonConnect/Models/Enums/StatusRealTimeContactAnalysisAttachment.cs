using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Status of the attachment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusRealTimeContactAnalysisAttachment>))]
public sealed class StatusRealTimeContactAnalysisAttachment : OpenStringEnum<StatusRealTimeContactAnalysisAttachment>
{
    private StatusRealTimeContactAnalysisAttachment(string value) : base(value)
    {
    }

    public static readonly StatusRealTimeContactAnalysisAttachment Approved = new("APPROVED");

    public static readonly StatusRealTimeContactAnalysisAttachment Rejected = new("REJECTED");

    public static readonly StatusRealTimeContactAnalysisAttachment InProgress = new("IN_PROGRESS");

    public TResult Match<TResult>(Func<TResult> onApproved,
        Func<TResult> onRejected,
        Func<TResult> onInProgress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Approved => onApproved(),
            _ when this == Rejected => onRejected(),
            _ when this == InProgress => onInProgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onApproved, Action onRejected, Action onInProgress, Action<string> otherwise)
    {
        if (this == Approved) onApproved();
        else if (this == Rejected) onRejected();
        else if (this == InProgress) onInProgress();
        else otherwise(Value);
    }
}
