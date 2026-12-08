using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The unit for the interval. The following are valid values: HOURLY: The interval is measured in hours.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UnitAmazonConnectServiceSubscriptionsApi>))]
public sealed class UnitAmazonConnectServiceSubscriptionsApi : OpenStringEnum<UnitAmazonConnectServiceSubscriptionsApi>
{
    private UnitAmazonConnectServiceSubscriptionsApi(string value) : base(value)
    {
    }

    public static readonly UnitAmazonConnectServiceSubscriptionsApi Hourly = new("HOURLY");

    public TResult Match<TResult>(Func<TResult> onHourly, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hourly => onHourly(),
            _ => otherwise(Value)
        };

    public void Match(Action onHourly, Action<string> otherwise)
    {
        if (this == Hourly) onHourly();
        else otherwise(Value);
    }
}
