using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonConnectServiceWatchlistApi>))]
public sealed class XAmzTargetAmazonConnectServiceWatchlistApi : OpenStringEnum<XAmzTargetAmazonConnectServiceWatchlistApi>
{
    private XAmzTargetAmazonConnectServiceWatchlistApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonConnectServiceWatchlistApi VoiceIdCreateWatchlist = new(
        "VoiceID.CreateWatchlist");

    public TResult Match<TResult>(Func<TResult> onVoiceIdCreateWatchlist, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdCreateWatchlist => onVoiceIdCreateWatchlist(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdCreateWatchlist, Action<string> otherwise)
    {
        if (this == VoiceIdCreateWatchlist) onVoiceIdCreateWatchlist();
        else otherwise(Value);
    }
}
