using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of the view.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeViewSummary>))]
public sealed class TypeViewSummary : OpenStringEnum<TypeViewSummary>
{
    private TypeViewSummary(string value) : base(value)
    {
    }

    public static readonly TypeViewSummary CustomerManaged = new("CUSTOMER_MANAGED");

    public static readonly TypeViewSummary AwsManaged = new("AWS_MANAGED");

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
