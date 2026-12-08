using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The channels agents can handle in the Contact Control Panel (CCP) for this routing profile.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChannelRoutingProfileQueueReference>))]
public sealed class ChannelRoutingProfileQueueReference : OpenStringEnum<ChannelRoutingProfileQueueReference>
{
    private ChannelRoutingProfileQueueReference(string value) : base(value)
    {
    }

    public static readonly ChannelRoutingProfileQueueReference Voice = new("VOICE");

    public static readonly ChannelRoutingProfileQueueReference Chat = new("CHAT");

    public static readonly ChannelRoutingProfileQueueReference Task = new("TASK");

    public static readonly ChannelRoutingProfileQueueReference Email = new("EMAIL");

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
