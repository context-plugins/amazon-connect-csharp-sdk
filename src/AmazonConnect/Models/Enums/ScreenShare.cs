using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The screen sharing capability that is enabled for the participant. SEND indicates the participant can share their screen.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScreenShare>))]
public sealed class ScreenShare : OpenStringEnum<ScreenShare>
{
    private ScreenShare(string value) : base(value)
    {
    }

    public static readonly ScreenShare Send = new("SEND");

    public TResult Match<TResult>(Func<TResult> onSend, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Send => onSend(),
            _ => otherwise(Value)
        };

    public void Match(Action onSend, Action<string> otherwise)
    {
        if (this == Send) onSend();
        else otherwise(Value);
    }
}
