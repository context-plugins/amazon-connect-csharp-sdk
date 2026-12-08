using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartSpeakerEnrollmentJob>))]
public sealed class XAmzTargetStartSpeakerEnrollmentJob : OpenStringEnum<XAmzTargetStartSpeakerEnrollmentJob>
{
    private XAmzTargetStartSpeakerEnrollmentJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartSpeakerEnrollmentJob VoiceIdStartSpeakerEnrollmentJob = new(
        "VoiceID.StartSpeakerEnrollmentJob");

    public TResult Match<TResult>(Func<TResult> onVoiceIdStartSpeakerEnrollmentJob, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdStartSpeakerEnrollmentJob => onVoiceIdStartSpeakerEnrollmentJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdStartSpeakerEnrollmentJob, Action<string> otherwise)
    {
        if (this == VoiceIdStartSpeakerEnrollmentJob) onVoiceIdStartSpeakerEnrollmentJob();
        else otherwise(Value);
    }
}
