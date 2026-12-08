using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeFraudster>))]
public sealed class XAmzTargetDescribeFraudster : OpenStringEnum<XAmzTargetDescribeFraudster>
{
    private XAmzTargetDescribeFraudster(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeFraudster VoiceIdDescribeFraudster = new("VoiceID.DescribeFraudster");

    public TResult Match<TResult>(Func<TResult> onVoiceIdDescribeFraudster, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdDescribeFraudster => onVoiceIdDescribeFraudster(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdDescribeFraudster, Action<string> otherwise)
    {
        if (this == VoiceIdDescribeFraudster) onVoiceIdDescribeFraudster();
        else otherwise(Value);
    }
}
