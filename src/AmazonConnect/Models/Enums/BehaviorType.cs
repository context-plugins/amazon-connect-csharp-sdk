using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Specifies the other channels that can be routed to an agent handling their current channel.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BehaviorType>))]
public sealed class BehaviorType : OpenStringEnum<BehaviorType>
{
    private BehaviorType(string value) : base(value)
    {
    }

    public static readonly BehaviorType RouteCurrentChannelOnly = new("ROUTE_CURRENT_CHANNEL_ONLY");

    public static readonly BehaviorType RouteAnyChannel = new("ROUTE_ANY_CHANNEL");

    public TResult Match<TResult>(Func<TResult> onRouteCurrentChannelOnly,
        Func<TResult> onRouteAnyChannel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RouteCurrentChannelOnly => onRouteCurrentChannelOnly(),
            _ when this == RouteAnyChannel => onRouteAnyChannel(),
            _ => otherwise(Value)
        };

    public void Match(Action onRouteCurrentChannelOnly, Action onRouteAnyChannel, Action<string> otherwise)
    {
        if (this == RouteCurrentChannelOnly) onRouteCurrentChannelOnly();
        else if (this == RouteAnyChannel) onRouteAnyChannel();
        else otherwise(Value);
    }
}
