using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Whether the override will be defined as a standard or as a recurring event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OverrideType>))]
public sealed class OverrideType : OpenStringEnum<OverrideType>
{
    private OverrideType(string value) : base(value)
    {
    }

    public static readonly OverrideType Standard = new("STANDARD");

    public static readonly OverrideType Open = new("OPEN");

    public static readonly OverrideType Closed = new("CLOSED");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onOpen,
        Func<TResult> onClosed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == Open => onOpen(),
            _ when this == Closed => onClosed(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onOpen, Action onClosed, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == Open) onOpen();
        else if (this == Closed) onClosed();
        else otherwise(Value);
    }
}
