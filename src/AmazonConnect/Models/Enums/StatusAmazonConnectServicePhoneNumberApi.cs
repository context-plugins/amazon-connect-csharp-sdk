using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonConnectServicePhoneNumberApi>))]
public sealed class StatusAmazonConnectServicePhoneNumberApi : OpenStringEnum<StatusAmazonConnectServicePhoneNumberApi>
{
    private StatusAmazonConnectServicePhoneNumberApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonConnectServicePhoneNumberApi Claimed = new("CLAIMED");

    public static readonly StatusAmazonConnectServicePhoneNumberApi InProgress = new("IN_PROGRESS");

    public static readonly StatusAmazonConnectServicePhoneNumberApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onClaimed,
        Func<TResult> onInProgress,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Claimed => onClaimed(),
            _ when this == InProgress => onInProgress(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onClaimed, Action onInProgress, Action onFailed, Action<string> otherwise)
    {
        if (this == Claimed) onClaimed();
        else if (this == InProgress) onInProgress();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
