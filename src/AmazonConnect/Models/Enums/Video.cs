using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The configuration having the video and screen sharing capabilities for participants over the call.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Video>))]
public sealed class Video : OpenStringEnum<Video>
{
    private Video(string value) : base(value)
    {
    }

    public static readonly Video Send = new("SEND");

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
