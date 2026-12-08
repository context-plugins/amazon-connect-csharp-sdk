using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The channels that agents can handle in the Contact Control Panel (CCP).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChannelMediaConcurrency>))]
public sealed class ChannelMediaConcurrency : OpenStringEnum<ChannelMediaConcurrency>
{
    private ChannelMediaConcurrency(string value) : base(value)
    {
    }

    public static readonly ChannelMediaConcurrency Voice = new("VOICE");

    public static readonly ChannelMediaConcurrency Chat = new("CHAT");

    public static readonly ChannelMediaConcurrency Task = new("TASK");

    public static readonly ChannelMediaConcurrency Email = new("EMAIL");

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
