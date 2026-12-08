using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The channel for this voice enhancement configuration. Only VOICE is supported for this data type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChannelVoiceEnhancementConfig>))]
public sealed class ChannelVoiceEnhancementConfig : OpenStringEnum<ChannelVoiceEnhancementConfig>
{
    private ChannelVoiceEnhancementConfig(string value) : base(value)
    {
    }

    public static readonly ChannelVoiceEnhancementConfig Voice = new("VOICE");

    public static readonly ChannelVoiceEnhancementConfig Chat = new("CHAT");

    public static readonly ChannelVoiceEnhancementConfig Task = new("TASK");

    public static readonly ChannelVoiceEnhancementConfig Email = new("EMAIL");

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
