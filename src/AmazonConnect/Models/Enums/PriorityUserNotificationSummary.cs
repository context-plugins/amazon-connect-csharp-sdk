using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The priority level of the notification.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PriorityUserNotificationSummary>))]
public sealed class PriorityUserNotificationSummary : OpenStringEnum<PriorityUserNotificationSummary>
{
    private PriorityUserNotificationSummary(string value) : base(value)
    {
    }

    public static readonly PriorityUserNotificationSummary Urgent = new("URGENT");

    public static readonly PriorityUserNotificationSummary High = new("HIGH");

    public static readonly PriorityUserNotificationSummary Low = new("LOW");

    public TResult Match<TResult>(Func<TResult> onUrgent,
        Func<TResult> onHigh,
        Func<TResult> onLow,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Urgent => onUrgent(),
            _ when this == High => onHigh(),
            _ when this == Low => onLow(),
            _ => otherwise(Value)
        };

    public void Match(Action onUrgent, Action onHigh, Action onLow, Action<string> otherwise)
    {
        if (this == Urgent) onUrgent();
        else if (this == High) onHigh();
        else if (this == Low) onLow();
        else otherwise(Value);
    }
}
