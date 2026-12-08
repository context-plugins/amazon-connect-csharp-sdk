using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The channel for this phone number configuration. Only VOICE is supported for this data type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChannelPhoneNumberConfig>))]
public sealed class ChannelPhoneNumberConfig : OpenStringEnum<ChannelPhoneNumberConfig>
{
    private ChannelPhoneNumberConfig(string value) : base(value)
    {
    }

    public static readonly ChannelPhoneNumberConfig Voice = new("VOICE");

    public static readonly ChannelPhoneNumberConfig Chat = new("CHAT");

    public static readonly ChannelPhoneNumberConfig Task = new("TASK");

    public static readonly ChannelPhoneNumberConfig Email = new("EMAIL");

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
