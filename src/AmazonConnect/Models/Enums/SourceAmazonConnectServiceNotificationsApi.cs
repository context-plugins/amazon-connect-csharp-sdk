using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The source that created the notification. Valid values are CUSTOMER, RULES, and SYSTEM.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceAmazonConnectServiceNotificationsApi>))]
public sealed class SourceAmazonConnectServiceNotificationsApi : OpenStringEnum<SourceAmazonConnectServiceNotificationsApi>
{
    private SourceAmazonConnectServiceNotificationsApi(string value) : base(value)
    {
    }

    public static readonly SourceAmazonConnectServiceNotificationsApi Customer = new("CUSTOMER");

    public static readonly SourceAmazonConnectServiceNotificationsApi Rules = new("RULES");

    public static readonly SourceAmazonConnectServiceNotificationsApi System = new("SYSTEM");

    public TResult Match<TResult>(Func<TResult> onCustomer,
        Func<TResult> onRules,
        Func<TResult> onSystem,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Customer => onCustomer(),
            _ when this == Rules => onRules(),
            _ when this == System => onSystem(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustomer, Action onRules, Action onSystem, Action<string> otherwise)
    {
        if (this == Customer) onCustomer();
        else if (this == Rules) onRules();
        else if (this == System) onSystem();
        else otherwise(Value);
    }
}
