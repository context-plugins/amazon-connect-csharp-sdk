using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The phone type. Valid values: SOFT_PHONE, DESK_PHONE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PhoneType>))]
public sealed class PhoneType : OpenStringEnum<PhoneType>
{
    private PhoneType(string value) : base(value)
    {
    }

    public static readonly PhoneType SoftPhone = new("SOFT_PHONE");

    public static readonly PhoneType DeskPhone = new("DESK_PHONE");

    public TResult Match<TResult>(Func<TResult> onSoftPhone,
        Func<TResult> onDeskPhone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SoftPhone => onSoftPhone(),
            _ when this == DeskPhone => onDeskPhone(),
            _ => otherwise(Value)
        };

    public void Match(Action onSoftPhone, Action onDeskPhone, Action<string> otherwise)
    {
        if (this == SoftPhone) onSoftPhone();
        else if (this == DeskPhone) onDeskPhone();
        else otherwise(Value);
    }
}
