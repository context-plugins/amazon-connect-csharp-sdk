using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The status of the notification for this user. Valid values are READ, UNREAD, and HIDDEN.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NotificationStatus>))]
public sealed class NotificationStatus : OpenStringEnum<NotificationStatus>
{
    private NotificationStatus(string value) : base(value)
    {
    }

    public static readonly NotificationStatus Read = new("READ");

    public static readonly NotificationStatus Unread = new("UNREAD");

    public static readonly NotificationStatus Hidden = new("HIDDEN");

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
