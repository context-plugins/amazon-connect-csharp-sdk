using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The status of enabling the Kinesis stream as a destination for export.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonConnectServiceEventStreamsApi>))]
public sealed class StatusAmazonConnectServiceEventStreamsApi : OpenStringEnum<StatusAmazonConnectServiceEventStreamsApi>
{
    private StatusAmazonConnectServiceEventStreamsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonConnectServiceEventStreamsApi Healthy = new("HEALTHY");

    public static readonly StatusAmazonConnectServiceEventStreamsApi Unhealthy = new("UNHEALTHY");

    public TResult Match<TResult>(Func<TResult> onHealthy,
        Func<TResult> onUnhealthy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Healthy => onHealthy(),
            _ when this == Unhealthy => onUnhealthy(),
            _ => otherwise(Value)
        };

    public void Match(Action onHealthy, Action onUnhealthy, Action<string> otherwise)
    {
        if (this == Healthy) onHealthy();
        else if (this == Unhealthy) onUnhealthy();
        else otherwise(Value);
    }
}
