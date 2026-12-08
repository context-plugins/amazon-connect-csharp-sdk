using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonConnectServiceSpeakerApi>))]
public sealed class XAmzTargetAmazonConnectServiceSpeakerApi : OpenStringEnum<XAmzTargetAmazonConnectServiceSpeakerApi>
{
    private XAmzTargetAmazonConnectServiceSpeakerApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonConnectServiceSpeakerApi VoiceIdDeleteSpeaker = new("VoiceID.DeleteSpeaker");

    public TResult Match<TResult>(Func<TResult> onVoiceIdDeleteSpeaker, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdDeleteSpeaker => onVoiceIdDeleteSpeaker(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdDeleteSpeaker, Action<string> otherwise)
    {
        if (this == VoiceIdDeleteSpeaker) onVoiceIdDeleteSpeaker();
        else otherwise(Value);
    }
}
