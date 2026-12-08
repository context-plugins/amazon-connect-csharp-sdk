using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateDomain>))]
public sealed class XAmzTargetUpdateDomain : OpenStringEnum<XAmzTargetUpdateDomain>
{
    private XAmzTargetUpdateDomain(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateDomain VoiceIdUpdateDomain = new("VoiceID.UpdateDomain");

    public TResult Match<TResult>(Func<TResult> onVoiceIdUpdateDomain, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdUpdateDomain => onVoiceIdUpdateDomain(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdUpdateDomain, Action<string> otherwise)
    {
        if (this == VoiceIdUpdateDomain) onVoiceIdUpdateDomain();
        else otherwise(Value);
    }
}
