using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDomains>))]
public sealed class XAmzTargetListDomains : OpenStringEnum<XAmzTargetListDomains>
{
    private XAmzTargetListDomains(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDomains VoiceIdListDomains = new("VoiceID.ListDomains");

    public TResult Match<TResult>(Func<TResult> onVoiceIdListDomains, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdListDomains => onVoiceIdListDomains(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdListDomains, Action<string> otherwise)
    {
        if (this == VoiceIdListDomains) onVoiceIdListDomains();
        else otherwise(Value);
    }
}
