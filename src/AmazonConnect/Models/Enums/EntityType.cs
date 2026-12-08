using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of entity associated with the authorization code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EntityType>))]
public sealed class EntityType : OpenStringEnum<EntityType>
{
    private EntityType(string value) : base(value)
    {
    }

    public static readonly EntityType CustomerProfile = new("CUSTOMER_PROFILE");

    public TResult Match<TResult>(Func<TResult> onCustomerProfile, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CustomerProfile => onCustomerProfile(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustomerProfile, Action<string> otherwise)
    {
        if (this == CustomerProfile) onCustomerProfile();
        else otherwise(Value);
    }
}
