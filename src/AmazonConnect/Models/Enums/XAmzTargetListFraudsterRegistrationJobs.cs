using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListFraudsterRegistrationJobs>))]
public sealed class XAmzTargetListFraudsterRegistrationJobs : OpenStringEnum<XAmzTargetListFraudsterRegistrationJobs>
{
    private XAmzTargetListFraudsterRegistrationJobs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListFraudsterRegistrationJobs VoiceIdListFraudsterRegistrationJobs = new(
        "VoiceID.ListFraudsterRegistrationJobs");

    public TResult Match<TResult>(Func<TResult> onVoiceIdListFraudsterRegistrationJobs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdListFraudsterRegistrationJobs => onVoiceIdListFraudsterRegistrationJobs(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdListFraudsterRegistrationJobs, Action<string> otherwise)
    {
        if (this == VoiceIdListFraudsterRegistrationJobs) onVoiceIdListFraudsterRegistrationJobs();
        else otherwise(Value);
    }
}
