using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The channel of the contact. Only CHAT is supported. This API does not support VOICE. If you attempt to use it for the VOICE channel, an InvalidRequestException error occurs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChannelListRealtimeContactAnalysisSegmentsV2Response>))]
public sealed class ChannelListRealtimeContactAnalysisSegmentsV2Response : OpenStringEnum<ChannelListRealtimeContactAnalysisSegmentsV2Response>
{
    private ChannelListRealtimeContactAnalysisSegmentsV2Response(string value) : base(value)
    {
    }

    public static readonly ChannelListRealtimeContactAnalysisSegmentsV2Response Voice = new("VOICE");

    public static readonly ChannelListRealtimeContactAnalysisSegmentsV2Response Chat = new("CHAT");

    public TResult Match<TResult>(Func<TResult> onVoice, Func<TResult> onChat, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Voice => onVoice(),
            _ when this == Chat => onChat(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoice, Action onChat, Action<string> otherwise)
    {
        if (this == Voice) onVoice();
        else if (this == Chat) onChat();
        else otherwise(Value);
    }
}
