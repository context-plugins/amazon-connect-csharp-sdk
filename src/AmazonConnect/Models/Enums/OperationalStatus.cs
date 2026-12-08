using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Indicates whether the status is open or closed during the override period. This status determines how the override modifies the base hours of operation schedule.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperationalStatus>))]
public sealed class OperationalStatus : OpenStringEnum<OperationalStatus>
{
    private OperationalStatus(string value) : base(value)
    {
    }

    public static readonly OperationalStatus Open = new("OPEN");

    public static readonly OperationalStatus Closed = new("CLOSED");

    public TResult Match<TResult>(Func<TResult> onOpen, Func<TResult> onClosed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Open => onOpen(),
            _ when this == Closed => onClosed(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpen, Action onClosed, Action<string> otherwise)
    {
        if (this == Open) onOpen();
        else if (this == Closed) onClosed();
        else otherwise(Value);
    }
}
