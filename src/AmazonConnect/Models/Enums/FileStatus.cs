using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The current status of the attached file.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FileStatus>))]
public sealed class FileStatus : OpenStringEnum<FileStatus>
{
    private FileStatus(string value) : base(value)
    {
    }

    public static readonly FileStatus Approved = new("APPROVED");

    public static readonly FileStatus Rejected = new("REJECTED");

    public static readonly FileStatus Processing = new("PROCESSING");

    public static readonly FileStatus Failed = new("FAILED");

    public static readonly FileStatus Drafting = new("DRAFTING");

    public TResult Match<TResult>(Func<TResult> onApproved,
        Func<TResult> onRejected,
        Func<TResult> onProcessing,
        Func<TResult> onFailed,
        Func<TResult> onDrafting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Approved => onApproved(),
            _ when this == Rejected => onRejected(),
            _ when this == Processing => onProcessing(),
            _ when this == Failed => onFailed(),
            _ when this == Drafting => onDrafting(),
            _ => otherwise(Value)
        };

    public void Match(Action onApproved,
        Action onRejected,
        Action onProcessing,
        Action onFailed,
        Action onDrafting,
        Action<string> otherwise)
    {
        if (this == Approved) onApproved();
        else if (this == Rejected) onRejected();
        else if (this == Processing) onProcessing();
        else if (this == Failed) onFailed();
        else if (this == Drafting) onDrafting();
        else otherwise(Value);
    }
}
