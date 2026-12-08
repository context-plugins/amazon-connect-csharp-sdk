using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Status of the attachment reference type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonConnectServiceContactsApi>))]
public sealed class StatusAmazonConnectServiceContactsApi : OpenStringEnum<StatusAmazonConnectServiceContactsApi>
{
    private StatusAmazonConnectServiceContactsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonConnectServiceContactsApi Available = new("AVAILABLE");

    public static readonly StatusAmazonConnectServiceContactsApi Deleted = new("DELETED");

    public static readonly StatusAmazonConnectServiceContactsApi Approved = new("APPROVED");

    public static readonly StatusAmazonConnectServiceContactsApi Rejected = new("REJECTED");

    public static readonly StatusAmazonConnectServiceContactsApi Processing = new("PROCESSING");

    public static readonly StatusAmazonConnectServiceContactsApi Failed = new("FAILED");

    public static readonly StatusAmazonConnectServiceContactsApi Drafting = new("DRAFTING");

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
