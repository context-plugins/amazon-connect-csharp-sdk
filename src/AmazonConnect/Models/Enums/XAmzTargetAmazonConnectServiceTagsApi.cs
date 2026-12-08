using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonConnectServiceTagsApi>))]
public sealed class XAmzTargetAmazonConnectServiceTagsApi : OpenStringEnum<XAmzTargetAmazonConnectServiceTagsApi>
{
    private XAmzTargetAmazonConnectServiceTagsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonConnectServiceTagsApi VoiceIdListTagsForResource = new(
        "VoiceID.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onVoiceIdListTagsForResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdListTagsForResource => onVoiceIdListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdListTagsForResource, Action<string> otherwise)
    {
        if (this == VoiceIdListTagsForResource) onVoiceIdListTagsForResource();
        else otherwise(Value);
    }
}
