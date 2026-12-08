using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The channel used for grouping and filters.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChannelDimensions>))]
public sealed class ChannelDimensions : OpenStringEnum<ChannelDimensions>
{
    private ChannelDimensions(string value) : base(value)
    {
    }

    public static readonly ChannelDimensions Voice = new("VOICE");

    public static readonly ChannelDimensions Chat = new("CHAT");

    public static readonly ChannelDimensions Task = new("TASK");

    public static readonly ChannelDimensions Email = new("EMAIL");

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
