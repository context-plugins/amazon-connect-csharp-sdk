using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateWatchlist>))]
public sealed class XAmzTargetUpdateWatchlist : OpenStringEnum<XAmzTargetUpdateWatchlist>
{
    private XAmzTargetUpdateWatchlist(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateWatchlist VoiceIdUpdateWatchlist = new("VoiceID.UpdateWatchlist");

    public TResult Match<TResult>(Func<TResult> onVoiceIdUpdateWatchlist, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdUpdateWatchlist => onVoiceIdUpdateWatchlist(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdUpdateWatchlist, Action<string> otherwise)
    {
        if (this == VoiceIdUpdateWatchlist) onVoiceIdUpdateWatchlist();
        else otherwise(Value);
    }
}
