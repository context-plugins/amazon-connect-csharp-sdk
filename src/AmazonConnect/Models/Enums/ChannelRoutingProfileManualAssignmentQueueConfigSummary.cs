using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The channels this queue supports. Valid Values: CHAT | TASK | EMAIL VOICE is not supported. The information shown below is incorrect. We're working to correct it.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChannelRoutingProfileManualAssignmentQueueConfigSummary>))]
public sealed class ChannelRoutingProfileManualAssignmentQueueConfigSummary : OpenStringEnum<ChannelRoutingProfileManualAssignmentQueueConfigSummary>
{
    private ChannelRoutingProfileManualAssignmentQueueConfigSummary(string value) : base(value)
    {
    }

    public static readonly ChannelRoutingProfileManualAssignmentQueueConfigSummary Voice = new("VOICE");

    public static readonly ChannelRoutingProfileManualAssignmentQueueConfigSummary Chat = new("CHAT");

    public static readonly ChannelRoutingProfileManualAssignmentQueueConfigSummary Task = new("TASK");

    public static readonly ChannelRoutingProfileManualAssignmentQueueConfigSummary Email = new("EMAIL");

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
