using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The name of the field on which to sort.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FieldName>))]
public sealed class FieldName : OpenStringEnum<FieldName>
{
    private FieldName(string value) : base(value)
    {
    }

    public static readonly FieldName InitiationTimestamp = new("INITIATION_TIMESTAMP");

    public static readonly FieldName ScheduledTimestamp = new("SCHEDULED_TIMESTAMP");

    public static readonly FieldName ConnectedToAgentTimestamp = new("CONNECTED_TO_AGENT_TIMESTAMP");

    public static readonly FieldName DisconnectTimestamp = new("DISCONNECT_TIMESTAMP");

    public static readonly FieldName InitiationMethod = new("INITIATION_METHOD");

    public static readonly FieldName Channel = new("CHANNEL");

    public static readonly FieldName ExpiryTimestamp = new("EXPIRY_TIMESTAMP");

    public TResult Match<TResult>(Func<TResult> onInitiationTimestamp,
        Func<TResult> onScheduledTimestamp,
        Func<TResult> onConnectedToAgentTimestamp,
        Func<TResult> onDisconnectTimestamp,
        Func<TResult> onInitiationMethod,
        Func<TResult> onChannel,
        Func<TResult> onExpiryTimestamp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InitiationTimestamp => onInitiationTimestamp(),
            _ when this == ScheduledTimestamp => onScheduledTimestamp(),
            _ when this == ConnectedToAgentTimestamp => onConnectedToAgentTimestamp(),
            _ when this == DisconnectTimestamp => onDisconnectTimestamp(),
            _ when this == InitiationMethod => onInitiationMethod(),
            _ when this == Channel => onChannel(),
            _ when this == ExpiryTimestamp => onExpiryTimestamp(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitiationTimestamp,
        Action onScheduledTimestamp,
        Action onConnectedToAgentTimestamp,
        Action onDisconnectTimestamp,
        Action onInitiationMethod,
        Action onChannel,
        Action onExpiryTimestamp,
        Action<string> otherwise)
    {
        if (this == InitiationTimestamp) onInitiationTimestamp();
        else if (this == ScheduledTimestamp) onScheduledTimestamp();
        else if (this == ConnectedToAgentTimestamp) onConnectedToAgentTimestamp();
        else if (this == DisconnectTimestamp) onDisconnectTimestamp();
        else if (this == InitiationMethod) onInitiationMethod();
        else if (this == Channel) onChannel();
        else if (this == ExpiryTimestamp) onExpiryTimestamp();
        else otherwise(Value);
    }
}
