using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteFraudster>))]
public sealed class XAmzTargetDeleteFraudster : OpenStringEnum<XAmzTargetDeleteFraudster>
{
    private XAmzTargetDeleteFraudster(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteFraudster VoiceIdDeleteFraudster = new("VoiceID.DeleteFraudster");

    public TResult Match<TResult>(Func<TResult> onVoiceIdDeleteFraudster, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdDeleteFraudster => onVoiceIdDeleteFraudster(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdDeleteFraudster, Action<string> otherwise)
    {
        if (this == VoiceIdDeleteFraudster) onVoiceIdDeleteFraudster();
        else otherwise(Value);
    }
}
