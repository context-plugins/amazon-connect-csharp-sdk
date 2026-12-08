using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The priority level of the notification. Valid values are HIGH and LOW. High priority notifications are displayed above low priority notifications.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PriorityNotificationsRequest>))]
public sealed class PriorityNotificationsRequest : OpenStringEnum<PriorityNotificationsRequest>
{
    private PriorityNotificationsRequest(string value) : base(value)
    {
    }

    public static readonly PriorityNotificationsRequest High = new("HIGH");

    public static readonly PriorityNotificationsRequest Low = new("LOW");

    public TResult Match<TResult>(Func<TResult> onHigh, Func<TResult> onLow, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == High => onHigh(),
            _ when this == Low => onLow(),
            _ => otherwise(Value)
        };

    public void Match(Action onHigh, Action onLow, Action<string> otherwise)
    {
        if (this == High) onHigh();
        else if (this == Low) onLow();
        else otherwise(Value);
    }
}
