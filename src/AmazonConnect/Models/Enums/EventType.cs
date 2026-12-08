using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of event that triggered the membership change. The following are valid values: LIVE: Real-time event triggered by a profile or calculated attribute change (Classic segments only). SCHEDULE: Event generated during a scheduled execution.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventType>))]
public sealed class EventType : OpenStringEnum<EventType>
{
    private EventType(string value) : base(value)
    {
    }

    public static readonly EventType Live = new("LIVE");

    public static readonly EventType Schedule = new("SCHEDULE");

    public TResult Match<TResult>(Func<TResult> onLive, Func<TResult> onSchedule, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Live => onLive(),
            _ when this == Schedule => onSchedule(),
            _ => otherwise(Value)
        };

    public void Match(Action onLive, Action onSchedule, Action<string> otherwise)
    {
        if (this == Live) onLive();
        else if (this == Schedule) onSchedule();
        else otherwise(Value);
    }
}
