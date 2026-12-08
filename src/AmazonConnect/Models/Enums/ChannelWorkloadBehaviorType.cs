using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Specifies the routing behavior for an agent handling their current channel and workload type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChannelWorkloadBehaviorType>))]
public sealed class ChannelWorkloadBehaviorType : OpenStringEnum<ChannelWorkloadBehaviorType>
{
    private ChannelWorkloadBehaviorType(string value) : base(value)
    {
    }

    public static readonly ChannelWorkloadBehaviorType RouteCurrentChannelCurrentWorkloadtypeOnly = new(
        "ROUTE_CURRENT_CHANNEL_CURRENT_WORKLOADTYPE_ONLY");

    public static readonly ChannelWorkloadBehaviorType RouteCurrentChannelAnyWorkloadtypeOnly = new(
        "ROUTE_CURRENT_CHANNEL_ANY_WORKLOADTYPE_ONLY");

    public static readonly ChannelWorkloadBehaviorType RouteAnyChannelAnyWorkloadType = new(
        "ROUTE_ANY_CHANNEL_ANY_WORKLOAD_TYPE");

    public TResult Match<TResult>(Func<TResult> onRouteCurrentChannelCurrentWorkloadtypeOnly,
        Func<TResult> onRouteCurrentChannelAnyWorkloadtypeOnly,
        Func<TResult> onRouteAnyChannelAnyWorkloadType,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RouteCurrentChannelCurrentWorkloadtypeOnly => onRouteCurrentChannelCurrentWorkloadtypeOnly(),
            _ when this == RouteCurrentChannelAnyWorkloadtypeOnly => onRouteCurrentChannelAnyWorkloadtypeOnly(),
            _ when this == RouteAnyChannelAnyWorkloadType => onRouteAnyChannelAnyWorkloadType(),
            _ => otherwise(Value)
        };

    public void Match(Action onRouteCurrentChannelCurrentWorkloadtypeOnly,
        Action onRouteCurrentChannelAnyWorkloadtypeOnly,
        Action onRouteAnyChannelAnyWorkloadType,
        Action<string> otherwise)
    {
        if (this == RouteCurrentChannelCurrentWorkloadtypeOnly) onRouteCurrentChannelCurrentWorkloadtypeOnly();
        else if (this == RouteCurrentChannelAnyWorkloadtypeOnly) onRouteCurrentChannelAnyWorkloadtypeOnly();
        else if (this == RouteAnyChannelAnyWorkloadType) onRouteAnyChannelAnyWorkloadType();
        else otherwise(Value);
    }
}
