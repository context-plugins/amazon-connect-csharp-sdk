using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonConnectServiceFraudsterRegistrationJobApi>))]
public sealed class XAmzTargetAmazonConnectServiceFraudsterRegistrationJobApi : OpenStringEnum<XAmzTargetAmazonConnectServiceFraudsterRegistrationJobApi>
{
    private XAmzTargetAmazonConnectServiceFraudsterRegistrationJobApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonConnectServiceFraudsterRegistrationJobApi VoiceIdDescribeFraudsterRegistrationJob = new(
        "VoiceID.DescribeFraudsterRegistrationJob");

    public TResult Match<TResult>(Func<TResult> onVoiceIdDescribeFraudsterRegistrationJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdDescribeFraudsterRegistrationJob => onVoiceIdDescribeFraudsterRegistrationJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdDescribeFraudsterRegistrationJob, Action<string> otherwise)
    {
        if (this == VoiceIdDescribeFraudsterRegistrationJob) onVoiceIdDescribeFraudsterRegistrationJob();
        else otherwise(Value);
    }
}
