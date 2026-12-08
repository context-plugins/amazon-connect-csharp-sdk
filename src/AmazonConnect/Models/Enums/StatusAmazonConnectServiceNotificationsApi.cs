using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The new status for the notification. Valid values are READ, UNREAD, and HIDDEN.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonConnectServiceNotificationsApi>))]
public sealed class StatusAmazonConnectServiceNotificationsApi : OpenStringEnum<StatusAmazonConnectServiceNotificationsApi>
{
    private StatusAmazonConnectServiceNotificationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonConnectServiceNotificationsApi Read = new("READ");

    public static readonly StatusAmazonConnectServiceNotificationsApi Unread = new("UNREAD");

    public static readonly StatusAmazonConnectServiceNotificationsApi Hidden = new("HIDDEN");

    public TResult Match<TResult>(Func<TResult> onRead,
        Func<TResult> onUnread,
        Func<TResult> onHidden,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Read => onRead(),
            _ when this == Unread => onUnread(),
            _ when this == Hidden => onHidden(),
            _ => otherwise(Value)
        };

    public void Match(Action onRead, Action onUnread, Action onHidden, Action<string> otherwise)
    {
        if (this == Read) onRead();
        else if (this == Unread) onUnread();
        else if (this == Hidden) onHidden();
        else otherwise(Value);
    }
}
