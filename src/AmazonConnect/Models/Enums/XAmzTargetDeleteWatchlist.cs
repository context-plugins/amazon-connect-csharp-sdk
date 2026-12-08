using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteWatchlist>))]
public sealed class XAmzTargetDeleteWatchlist : OpenStringEnum<XAmzTargetDeleteWatchlist>
{
    private XAmzTargetDeleteWatchlist(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteWatchlist VoiceIdDeleteWatchlist = new("VoiceID.DeleteWatchlist");

    public TResult Match<TResult>(Func<TResult> onVoiceIdDeleteWatchlist, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdDeleteWatchlist => onVoiceIdDeleteWatchlist(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdDeleteWatchlist, Action<string> otherwise)
    {
        if (this == VoiceIdDeleteWatchlist) onVoiceIdDeleteWatchlist();
        else otherwise(Value);
    }
}
