using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListSpeakers>))]
public sealed class XAmzTargetListSpeakers : OpenStringEnum<XAmzTargetListSpeakers>
{
    private XAmzTargetListSpeakers(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListSpeakers VoiceIdListSpeakers = new("VoiceID.ListSpeakers");

    public TResult Match<TResult>(Func<TResult> onVoiceIdListSpeakers, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdListSpeakers => onVoiceIdListSpeakers(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdListSpeakers, Action<string> otherwise)
    {
        if (this == VoiceIdListSpeakers) onVoiceIdListSpeakers();
        else otherwise(Value);
    }
}
