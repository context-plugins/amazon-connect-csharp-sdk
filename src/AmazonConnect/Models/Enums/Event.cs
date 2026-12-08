using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Whether the profile joined or left the segment. The following are valid values: JOINED: The profile joined the segment. LEFT: The profile left the segment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Event>))]
public sealed class Event : OpenStringEnum<Event>
{
    private Event(string value) : base(value)
    {
    }

    public static readonly Event Joined = new("JOINED");

    public static readonly Event Left = new("LEFT");

    public TResult Match<TResult>(Func<TResult> onJoined, Func<TResult> onLeft, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Joined => onJoined(),
            _ when this == Left => onLeft(),
            _ => otherwise(Value)
        };

    public void Match(Action onJoined, Action onLeft, Action<string> otherwise)
    {
        if (this == Joined) onJoined();
        else if (this == Left) onLeft();
        else otherwise(Value);
    }
}
