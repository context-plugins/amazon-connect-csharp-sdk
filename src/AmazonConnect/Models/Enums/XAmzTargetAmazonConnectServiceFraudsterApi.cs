using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonConnectServiceFraudsterApi>))]
public sealed class XAmzTargetAmazonConnectServiceFraudsterApi : OpenStringEnum<XAmzTargetAmazonConnectServiceFraudsterApi>
{
    private XAmzTargetAmazonConnectServiceFraudsterApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonConnectServiceFraudsterApi VoiceIdAssociateFraudster = new(
        "VoiceID.AssociateFraudster");

    public TResult Match<TResult>(Func<TResult> onVoiceIdAssociateFraudster, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdAssociateFraudster => onVoiceIdAssociateFraudster(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdAssociateFraudster, Action<string> otherwise)
    {
        if (this == VoiceIdAssociateFraudster) onVoiceIdAssociateFraudster();
        else otherwise(Value);
    }
}
