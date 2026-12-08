using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Notification priority.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PriorityAmazonConnectServiceRulesApi>))]
public sealed class PriorityAmazonConnectServiceRulesApi : OpenStringEnum<PriorityAmazonConnectServiceRulesApi>
{
    private PriorityAmazonConnectServiceRulesApi(string value) : base(value)
    {
    }

    public static readonly PriorityAmazonConnectServiceRulesApi High = new("HIGH");

    public static readonly PriorityAmazonConnectServiceRulesApi Low = new("LOW");

    public TResult Match<TResult>(Func<TResult> onHigh, Func<TResult> onLow, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == High => onHigh(),
            _ when this == Low => onLow(),
            _ => otherwise(Value)
        };

    public void Match(Action onHigh, Action onLow, Action<string> otherwise)
    {
        if (this == High) onHigh();
        else if (this == Low) onLow();
        else otherwise(Value);
    }
}
