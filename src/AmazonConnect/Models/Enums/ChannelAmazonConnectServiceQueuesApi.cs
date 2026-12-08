using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The channels this queue supports.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChannelAmazonConnectServiceQueuesApi>))]
public sealed class ChannelAmazonConnectServiceQueuesApi : OpenStringEnum<ChannelAmazonConnectServiceQueuesApi>
{
    private ChannelAmazonConnectServiceQueuesApi(string value) : base(value)
    {
    }

    public static readonly ChannelAmazonConnectServiceQueuesApi Voice = new("VOICE");

    public static readonly ChannelAmazonConnectServiceQueuesApi Chat = new("CHAT");

    public static readonly ChannelAmazonConnectServiceQueuesApi Task = new("TASK");

    public static readonly ChannelAmazonConnectServiceQueuesApi Email = new("EMAIL");

    public TResult Match<TResult>(Func<TResult> onVoice,
        Func<TResult> onChat,
        Func<TResult> onTask,
        Func<TResult> onEmail,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Voice => onVoice(),
            _ when this == Chat => onChat(),
            _ when this == Task => onTask(),
            _ when this == Email => onEmail(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoice, Action onChat, Action onTask, Action onEmail, Action<string> otherwise)
    {
        if (this == Voice) onVoice();
        else if (this == Chat) onChat();
        else if (this == Task) onTask();
        else if (this == Email) onEmail();
        else otherwise(Value);
    }
}
