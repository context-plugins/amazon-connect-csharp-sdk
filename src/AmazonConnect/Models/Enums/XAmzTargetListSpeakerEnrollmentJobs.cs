using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListSpeakerEnrollmentJobs>))]
public sealed class XAmzTargetListSpeakerEnrollmentJobs : OpenStringEnum<XAmzTargetListSpeakerEnrollmentJobs>
{
    private XAmzTargetListSpeakerEnrollmentJobs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListSpeakerEnrollmentJobs VoiceIdListSpeakerEnrollmentJobs = new(
        "VoiceID.ListSpeakerEnrollmentJobs");

    public TResult Match<TResult>(Func<TResult> onVoiceIdListSpeakerEnrollmentJobs, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdListSpeakerEnrollmentJobs => onVoiceIdListSpeakerEnrollmentJobs(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdListSpeakerEnrollmentJobs, Action<string> otherwise)
    {
        if (this == VoiceIdListSpeakerEnrollmentJobs) onVoiceIdListSpeakerEnrollmentJobs();
        else otherwise(Value);
    }
}
