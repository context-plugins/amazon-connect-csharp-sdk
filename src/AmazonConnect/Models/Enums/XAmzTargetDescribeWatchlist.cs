using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeWatchlist>))]
public sealed class XAmzTargetDescribeWatchlist : OpenStringEnum<XAmzTargetDescribeWatchlist>
{
    private XAmzTargetDescribeWatchlist(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeWatchlist VoiceIdDescribeWatchlist = new("VoiceID.DescribeWatchlist");

    public TResult Match<TResult>(Func<TResult> onVoiceIdDescribeWatchlist, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VoiceIdDescribeWatchlist => onVoiceIdDescribeWatchlist(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoiceIdDescribeWatchlist, Action<string> otherwise)
    {
        if (this == VoiceIdDescribeWatchlist) onVoiceIdDescribeWatchlist();
        else otherwise(Value);
    }
}
