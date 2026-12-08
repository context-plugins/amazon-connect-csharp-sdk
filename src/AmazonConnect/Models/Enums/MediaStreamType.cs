using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Information about the media stream used during the conversation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MediaStreamType>))]
public sealed class MediaStreamType : OpenStringEnum<MediaStreamType>
{
    private MediaStreamType(string value) : base(value)
    {
    }

    public static readonly MediaStreamType Audio = new("AUDIO");

    public static readonly MediaStreamType Video = new("VIDEO");

    public TResult Match<TResult>(Func<TResult> onAudio, Func<TResult> onVideo, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Audio => onAudio(),
            _ when this == Video => onVideo(),
            _ => otherwise(Value)
        };

    public void Match(Action onAudio, Action onVideo, Action<string> otherwise)
    {
        if (this == Audio) onAudio();
        else if (this == Video) onVideo();
        else otherwise(Value);
    }
}
