using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The gender with which the customer identifies.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Gender>))]
public sealed class Gender : OpenStringEnum<Gender>
{
    private Gender(string value) : base(value)
    {
    }

    public static readonly Gender Male = new("MALE");

    public static readonly Gender Female = new("FEMALE");

    public static readonly Gender Unspecified = new("UNSPECIFIED");

    public TResult Match<TResult>(Func<TResult> onMale,
        Func<TResult> onFemale,
        Func<TResult> onUnspecified,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Male => onMale(),
            _ when this == Female => onFemale(),
            _ when this == Unspecified => onUnspecified(),
            _ => otherwise(Value)
        };

    public void Match(Action onMale, Action onFemale, Action onUnspecified, Action<string> otherwise)
    {
        if (this == Male) onMale();
        else if (this == Female) onFemale();
        else if (this == Unspecified) onUnspecified();
        else otherwise(Value);
    }
}
