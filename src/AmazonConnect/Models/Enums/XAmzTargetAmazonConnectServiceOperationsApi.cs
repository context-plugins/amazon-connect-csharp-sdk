using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonConnectServiceOperationsApi>))]
public sealed class XAmzTargetAmazonConnectServiceOperationsApi : OpenStringEnum<XAmzTargetAmazonConnectServiceOperationsApi>
{
    private XAmzTargetAmazonConnectServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonConnectServiceOperationsApi VoiceIdEvaluateSession = new(
        "VoiceID.EvaluateSession");

    public TResult Match<TResult>(Func<TResult> onVoiceIdEvaluateSession, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdEvaluateSession => onVoiceIdEvaluateSession(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdEvaluateSession, Action<string> otherwise)
    {
        if (this == VoiceIdEvaluateSession) onVoiceIdEvaluateSession();
        else otherwise(Value);
    }
}
