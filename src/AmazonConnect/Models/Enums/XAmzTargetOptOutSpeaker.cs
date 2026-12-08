using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetOptOutSpeaker>))]
public sealed class XAmzTargetOptOutSpeaker : OpenStringEnum<XAmzTargetOptOutSpeaker>
{
    private XAmzTargetOptOutSpeaker(string value) : base(value)
    {
    }

    public static readonly XAmzTargetOptOutSpeaker VoiceIdOptOutSpeaker = new("VoiceID.OptOutSpeaker");

    public TResult Match<TResult>(Func<TResult> onVoiceIdOptOutSpeaker, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdOptOutSpeaker => onVoiceIdOptOutSpeaker(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdOptOutSpeaker, Action<string> otherwise)
    {
        if (this == VoiceIdOptOutSpeaker) onVoiceIdOptOutSpeaker();
        else otherwise(Value);
    }
}
