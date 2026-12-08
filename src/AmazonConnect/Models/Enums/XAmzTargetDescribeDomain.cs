using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeDomain>))]
public sealed class XAmzTargetDescribeDomain : OpenStringEnum<XAmzTargetDescribeDomain>
{
    private XAmzTargetDescribeDomain(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeDomain VoiceIdDescribeDomain = new("VoiceID.DescribeDomain");

    public TResult Match<TResult>(Func<TResult> onVoiceIdDescribeDomain, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdDescribeDomain => onVoiceIdDescribeDomain(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdDescribeDomain, Action<string> otherwise)
    {
        if (this == VoiceIdDescribeDomain) onVoiceIdDescribeDomain();
        else otherwise(Value);
    }
}
