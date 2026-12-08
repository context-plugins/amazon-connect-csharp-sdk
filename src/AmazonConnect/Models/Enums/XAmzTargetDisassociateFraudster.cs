using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisassociateFraudster>))]
public sealed class XAmzTargetDisassociateFraudster : OpenStringEnum<XAmzTargetDisassociateFraudster>
{
    private XAmzTargetDisassociateFraudster(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisassociateFraudster VoiceIdDisassociateFraudster = new(
        "VoiceID.DisassociateFraudster");

    public TResult Match<TResult>(Func<TResult> onVoiceIdDisassociateFraudster, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdDisassociateFraudster => onVoiceIdDisassociateFraudster(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdDisassociateFraudster, Action<string> otherwise)
    {
        if (this == VoiceIdDisassociateFraudster) onVoiceIdDisassociateFraudster();
        else otherwise(Value);
    }
}
