using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget VoiceIdCreateDomain = new("VoiceID.CreateDomain");

    public TResult Match<TResult>(Func<TResult> onVoiceIdCreateDomain, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdCreateDomain => onVoiceIdCreateDomain(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdCreateDomain, Action<string> otherwise)
    {
        if (this == VoiceIdCreateDomain) onVoiceIdCreateDomain();
        else otherwise(Value);
    }
}
