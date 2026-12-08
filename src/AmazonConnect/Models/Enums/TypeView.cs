using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of the view - CUSTOMER_MANAGED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeView>))]
public sealed class TypeView : OpenStringEnum<TypeView>
{
    private TypeView(string value) : base(value)
    {
    }

    public static readonly TypeView CustomerManaged = new("CUSTOMER_MANAGED");

    public static readonly TypeView AwsManaged = new("AWS_MANAGED");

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
