using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of the metric.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeMetricSummary>))]
public sealed class TypeMetricSummary : OpenStringEnum<TypeMetricSummary>
{
    private TypeMetricSummary(string value) : base(value)
    {
    }

    public static readonly TypeMetricSummary AwsManaged = new("AWS_MANAGED");

    public static readonly TypeMetricSummary CustomerManaged = new("CUSTOMER_MANAGED");

    public TResult Match<TResult>(Func<TResult> onAwsManaged,
        Func<TResult> onCustomerManaged,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsManaged => onAwsManaged(),
            _ when this == CustomerManaged => onCustomerManaged(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsManaged, Action onCustomerManaged, Action<string> otherwise)
    {
        if (this == AwsManaged) onAwsManaged();
        else if (this == CustomerManaged) onCustomerManaged();
        else otherwise(Value);
    }
}
