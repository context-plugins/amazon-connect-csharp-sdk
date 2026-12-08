using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// A condition that filters views by their type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ViewTypeCondition>))]
public sealed class ViewTypeCondition : OpenStringEnum<ViewTypeCondition>
{
    private ViewTypeCondition(string value) : base(value)
    {
    }

    public static readonly ViewTypeCondition CustomerManaged = new("CUSTOMER_MANAGED");

    public static readonly ViewTypeCondition AwsManaged = new("AWS_MANAGED");

    public TResult Match<TResult>(Func<TResult> onCustomerManaged,
        Func<TResult> onAwsManaged,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CustomerManaged => onCustomerManaged(),
            _ when this == AwsManaged => onAwsManaged(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustomerManaged, Action onAwsManaged, Action<string> otherwise)
    {
        if (this == CustomerManaged) onCustomerManaged();
        else if (this == AwsManaged) onAwsManaged();
        else otherwise(Value);
    }
}
