using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Whether agents with this routing profile will have their routing order calculated based on longest idle time or time since their last inbound contact.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AgentAvailabilityTimerRoutingProfilesRequest>))]
public sealed class AgentAvailabilityTimerRoutingProfilesRequest : OpenStringEnum<AgentAvailabilityTimerRoutingProfilesRequest>
{
    private AgentAvailabilityTimerRoutingProfilesRequest(string value) : base(value)
    {
    }

    public static readonly AgentAvailabilityTimerRoutingProfilesRequest TimeSinceLastActivity = new(
        "TIME_SINCE_LAST_ACTIVITY");

    public static readonly AgentAvailabilityTimerRoutingProfilesRequest TimeSinceLastInbound = new(
        "TIME_SINCE_LAST_INBOUND");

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
