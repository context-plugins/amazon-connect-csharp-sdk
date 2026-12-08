using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListFraudsters>))]
public sealed class XAmzTargetListFraudsters : OpenStringEnum<XAmzTargetListFraudsters>
{
    private XAmzTargetListFraudsters(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListFraudsters VoiceIdListFraudsters = new("VoiceID.ListFraudsters");

    public TResult Match<TResult>(Func<TResult> onVoiceIdListFraudsters, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdListFraudsters => onVoiceIdListFraudsters(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdListFraudsters, Action<string> otherwise)
    {
        if (this == VoiceIdListFraudsters) onVoiceIdListFraudsters();
        else otherwise(Value);
    }
}
