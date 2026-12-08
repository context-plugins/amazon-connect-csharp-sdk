using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Configuration settings for persistent connection. Only VOICE is supported for this data type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChannelPersistentConnectionConfig>))]
public sealed class ChannelPersistentConnectionConfig : OpenStringEnum<ChannelPersistentConnectionConfig>
{
    private ChannelPersistentConnectionConfig(string value) : base(value)
    {
    }

    public static readonly ChannelPersistentConnectionConfig Voice = new("VOICE");

    public static readonly ChannelPersistentConnectionConfig Chat = new("CHAT");

    public static readonly ChannelPersistentConnectionConfig Task = new("TASK");

    public static readonly ChannelPersistentConnectionConfig Email = new("EMAIL");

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
