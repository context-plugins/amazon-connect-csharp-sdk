using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Value>))]
public sealed class Value : OpenStringEnum<Value>
{
    private Value(string value) : base(value)
    {
    }

    public static readonly Value AccountProfile = new("ACCOUNT_PROFILE");

    public static readonly Value Profile = new("PROFILE");

    public TResult Match<TResult>(Func<TResult> onAccountProfile,
        Func<TResult> onProfile,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccountProfile => onAccountProfile(),
            _ when this == Profile => onProfile(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccountProfile, Action onProfile, Action<string> otherwise)
    {
        if (this == AccountProfile) onAccountProfile();
        else if (this == Profile) onProfile();
        else otherwise(Value);
    }
}
