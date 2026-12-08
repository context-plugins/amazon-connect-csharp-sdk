using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The direction from StartPosition from which to retrieve message. Default: BACKWARD when no StartPosition is provided, FORWARD with StartPosition.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScanDirection>))]
public sealed class ScanDirection : OpenStringEnum<ScanDirection>
{
    private ScanDirection(string value) : base(value)
    {
    }

    public static readonly ScanDirection Forward = new("FORWARD");

    public static readonly ScanDirection Backward = new("BACKWARD");

    public TResult Match<TResult>(Func<TResult> onForward, Func<TResult> onBackward, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Forward => onForward(),
            _ when this == Backward => onBackward(),
            _ => otherwise(Value)
        };

    public void Match(Action onForward, Action onBackward, Action<string> otherwise)
    {
        if (this == Forward) onForward();
        else if (this == Backward) onBackward();
        else otherwise(Value);
    }
}
