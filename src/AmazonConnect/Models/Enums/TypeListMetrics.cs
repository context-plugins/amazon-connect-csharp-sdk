using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeListMetrics>))]
public sealed class TypeListMetrics : OpenStringEnum<TypeListMetrics>
{
    private TypeListMetrics(string value) : base(value)
    {
    }

    public static readonly TypeListMetrics AwsManaged = new("AWS_MANAGED");

    public static readonly TypeListMetrics CustomerManaged = new("CUSTOMER_MANAGED");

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
