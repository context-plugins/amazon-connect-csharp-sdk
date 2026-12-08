using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Whether agents with this routing profile will have their routing order calculated based on time since their last inbound contact or longest idle time.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AgentAvailabilityTimer>))]
public sealed class AgentAvailabilityTimer : OpenStringEnum<AgentAvailabilityTimer>
{
    private AgentAvailabilityTimer(string value) : base(value)
    {
    }

    public static readonly AgentAvailabilityTimer TimeSinceLastActivity = new("TIME_SINCE_LAST_ACTIVITY");

    public static readonly AgentAvailabilityTimer TimeSinceLastInbound = new("TIME_SINCE_LAST_INBOUND");

    public TResult Match<TResult>(Func<TResult> onTimeSinceLastActivity,
        Func<TResult> onTimeSinceLastInbound,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TimeSinceLastActivity => onTimeSinceLastActivity(),
            _ when this == TimeSinceLastInbound => onTimeSinceLastInbound(),
            _ => otherwise(Value)
        };

    public void Match(Action onTimeSinceLastActivity, Action onTimeSinceLastInbound, Action<string> otherwise)
    {
        if (this == TimeSinceLastActivity) onTimeSinceLastActivity();
        else if (this == TimeSinceLastInbound) onTimeSinceLastInbound();
        else otherwise(Value);
    }
}
