using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Status of the contact analysis reference type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusContactAnalysisReference>))]
public sealed class StatusContactAnalysisReference : OpenStringEnum<StatusContactAnalysisReference>
{
    private StatusContactAnalysisReference(string value) : base(value)
    {
    }

    public static readonly StatusContactAnalysisReference Available = new("AVAILABLE");

    public static readonly StatusContactAnalysisReference Deleted = new("DELETED");

    public static readonly StatusContactAnalysisReference Approved = new("APPROVED");

    public static readonly StatusContactAnalysisReference Rejected = new("REJECTED");

    public static readonly StatusContactAnalysisReference Processing = new("PROCESSING");

    public static readonly StatusContactAnalysisReference Failed = new("FAILED");

    public static readonly StatusContactAnalysisReference Drafting = new("DRAFTING");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onDeleted,
        Func<TResult> onApproved,
        Func<TResult> onRejected,
        Func<TResult> onProcessing,
        Func<TResult> onFailed,
        Func<TResult> onDrafting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == Deleted => onDeleted(),
            _ when this == Approved => onApproved(),
            _ when this == Rejected => onRejected(),
            _ when this == Processing => onProcessing(),
            _ when this == Failed => onFailed(),
            _ when this == Drafting => onDrafting(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable,
        Action onDeleted,
        Action onApproved,
        Action onRejected,
        Action onProcessing,
        Action onFailed,
        Action onDrafting,
        Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == Deleted) onDeleted();
        else if (this == Approved) onApproved();
        else if (this == Rejected) onRejected();
        else if (this == Processing) onProcessing();
        else if (this == Failed) onFailed();
        else if (this == Drafting) onDrafting();
        else otherwise(Value);
    }
}
