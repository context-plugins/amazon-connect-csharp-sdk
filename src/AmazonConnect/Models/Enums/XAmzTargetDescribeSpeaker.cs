using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeSpeaker>))]
public sealed class XAmzTargetDescribeSpeaker : OpenStringEnum<XAmzTargetDescribeSpeaker>
{
    private XAmzTargetDescribeSpeaker(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeSpeaker VoiceIdDescribeSpeaker = new("VoiceID.DescribeSpeaker");

    public TResult Match<TResult>(Func<TResult> onVoiceIdDescribeSpeaker, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdDescribeSpeaker => onVoiceIdDescribeSpeaker(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdDescribeSpeaker, Action<string> otherwise)
    {
        if (this == VoiceIdDescribeSpeaker) onVoiceIdDescribeSpeaker();
        else otherwise(Value);
    }
}
