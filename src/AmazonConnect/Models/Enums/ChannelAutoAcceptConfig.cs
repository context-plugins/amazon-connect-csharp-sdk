using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The channel for this auto-accept configuration. Valid values: VOICE, CHAT, TASK, EMAIL.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChannelAutoAcceptConfig>))]
public sealed class ChannelAutoAcceptConfig : OpenStringEnum<ChannelAutoAcceptConfig>
{
    private ChannelAutoAcceptConfig(string value) : base(value)
    {
    }

    public static readonly ChannelAutoAcceptConfig Voice = new("VOICE");

    public static readonly ChannelAutoAcceptConfig Chat = new("CHAT");

    public static readonly ChannelAutoAcceptConfig Task = new("TASK");

    public static readonly ChannelAutoAcceptConfig Email = new("EMAIL");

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
