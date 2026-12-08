using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartFraudsterRegistrationJob>))]
public sealed class XAmzTargetStartFraudsterRegistrationJob : OpenStringEnum<XAmzTargetStartFraudsterRegistrationJob>
{
    private XAmzTargetStartFraudsterRegistrationJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartFraudsterRegistrationJob VoiceIdStartFraudsterRegistrationJob = new(
        "VoiceID.StartFraudsterRegistrationJob");

    public TResult Match<TResult>(Func<TResult> onVoiceIdStartFraudsterRegistrationJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdStartFraudsterRegistrationJob => onVoiceIdStartFraudsterRegistrationJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdStartFraudsterRegistrationJob, Action<string> otherwise)
    {
        if (this == VoiceIdStartFraudsterRegistrationJob) onVoiceIdStartFraudsterRegistrationJob();
        else otherwise(Value);
    }
}
