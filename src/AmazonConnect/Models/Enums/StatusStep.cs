using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Represents status of the Routing step.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusStep>))]
public sealed class StatusStep : OpenStringEnum<StatusStep>
{
    private StatusStep(string value) : base(value)
    {
    }

    public static readonly StatusStep Active = new("ACTIVE");

    public static readonly StatusStep Inactive = new("INACTIVE");

    public static readonly StatusStep Joined = new("JOINED");

    public static readonly StatusStep Expired = new("EXPIRED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onInactive,
        Func<TResult> onJoined,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ when this == Joined => onJoined(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action onJoined, Action onExpired, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else if (this == Joined) onJoined();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
