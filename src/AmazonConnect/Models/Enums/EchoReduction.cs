using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Makes echo reduction available to clients who connect to the meeting.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EchoReduction>))]
public sealed class EchoReduction : OpenStringEnum<EchoReduction>
{
    private EchoReduction(string value) : base(value)
    {
    }

    public static readonly EchoReduction Available = new("AVAILABLE");

    public static readonly EchoReduction Unavailable = new("UNAVAILABLE");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == Unavailable => onUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable, Action onUnavailable, Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == Unavailable) onUnavailable();
        else otherwise(Value);
    }
}
