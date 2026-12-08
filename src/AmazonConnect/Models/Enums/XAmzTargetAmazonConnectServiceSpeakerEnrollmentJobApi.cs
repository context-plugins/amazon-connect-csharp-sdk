using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonConnectServiceSpeakerEnrollmentJobApi>))]
public sealed class XAmzTargetAmazonConnectServiceSpeakerEnrollmentJobApi : OpenStringEnum<XAmzTargetAmazonConnectServiceSpeakerEnrollmentJobApi>
{
    private XAmzTargetAmazonConnectServiceSpeakerEnrollmentJobApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonConnectServiceSpeakerEnrollmentJobApi VoiceIdDescribeSpeakerEnrollmentJob = new(
        "VoiceID.DescribeSpeakerEnrollmentJob");

    public TResult Match<TResult>(Func<TResult> onVoiceIdDescribeSpeakerEnrollmentJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdDescribeSpeakerEnrollmentJob => onVoiceIdDescribeSpeakerEnrollmentJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdDescribeSpeakerEnrollmentJob, Action<string> otherwise)
    {
        if (this == VoiceIdDescribeSpeakerEnrollmentJob) onVoiceIdDescribeSpeakerEnrollmentJob();
        else otherwise(Value);
    }
}
