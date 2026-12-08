using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListWatchlists>))]
public sealed class XAmzTargetListWatchlists : OpenStringEnum<XAmzTargetListWatchlists>
{
    private XAmzTargetListWatchlists(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListWatchlists VoiceIdListWatchlists = new("VoiceID.ListWatchlists");

    public TResult Match<TResult>(Func<TResult> onVoiceIdListWatchlists, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdListWatchlists => onVoiceIdListWatchlists(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdListWatchlists, Action<string> otherwise)
    {
        if (this == VoiceIdListWatchlists) onVoiceIdListWatchlists();
        else otherwise(Value);
    }
}
