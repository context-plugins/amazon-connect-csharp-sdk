using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteDomain>))]
public sealed class XAmzTargetDeleteDomain : OpenStringEnum<XAmzTargetDeleteDomain>
{
    private XAmzTargetDeleteDomain(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteDomain VoiceIdDeleteDomain = new("VoiceID.DeleteDomain");

    public TResult Match<TResult>(Func<TResult> onVoiceIdDeleteDomain, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdDeleteDomain => onVoiceIdDeleteDomain(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdDeleteDomain, Action<string> otherwise)
    {
        if (this == VoiceIdDeleteDomain) onVoiceIdDeleteDomain();
        else otherwise(Value);
    }
}
