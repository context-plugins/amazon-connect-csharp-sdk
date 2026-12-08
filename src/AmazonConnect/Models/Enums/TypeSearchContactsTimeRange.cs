using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of timestamp to search.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeSearchContactsTimeRange>))]
public sealed class TypeSearchContactsTimeRange : OpenStringEnum<TypeSearchContactsTimeRange>
{
    private TypeSearchContactsTimeRange(string value) : base(value)
    {
    }

    public static readonly TypeSearchContactsTimeRange InitiationTimestamp = new("INITIATION_TIMESTAMP");

    public static readonly TypeSearchContactsTimeRange ScheduledTimestamp = new("SCHEDULED_TIMESTAMP");

    public static readonly TypeSearchContactsTimeRange ConnectedToAgentTimestamp = new("CONNECTED_TO_AGENT_TIMESTAMP");

    public static readonly TypeSearchContactsTimeRange DisconnectTimestamp = new("DISCONNECT_TIMESTAMP");

    public static readonly TypeSearchContactsTimeRange EnqueueTimestamp = new("ENQUEUE_TIMESTAMP");

    public TResult Match<TResult>(Func<TResult> onInitiationTimestamp,
        Func<TResult> onScheduledTimestamp,
        Func<TResult> onConnectedToAgentTimestamp,
        Func<TResult> onDisconnectTimestamp,
        Func<TResult> onEnqueueTimestamp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InitiationTimestamp => onInitiationTimestamp(),
            _ when this == ScheduledTimestamp => onScheduledTimestamp(),
            _ when this == ConnectedToAgentTimestamp => onConnectedToAgentTimestamp(),
            _ when this == DisconnectTimestamp => onDisconnectTimestamp(),
            _ when this == EnqueueTimestamp => onEnqueueTimestamp(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitiationTimestamp,
        Action onScheduledTimestamp,
        Action onConnectedToAgentTimestamp,
        Action onDisconnectTimestamp,
        Action onEnqueueTimestamp,
        Action<string> otherwise)
    {
        if (this == InitiationTimestamp) onInitiationTimestamp();
        else if (this == ScheduledTimestamp) onScheduledTimestamp();
        else if (this == ConnectedToAgentTimestamp) onConnectedToAgentTimestamp();
        else if (this == DisconnectTimestamp) onDisconnectTimestamp();
        else if (this == EnqueueTimestamp) onEnqueueTimestamp();
        else otherwise(Value);
    }
}
