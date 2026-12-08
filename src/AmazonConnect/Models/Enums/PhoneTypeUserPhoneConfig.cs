using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The phone type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PhoneTypeUserPhoneConfig>))]
public sealed class PhoneTypeUserPhoneConfig : OpenStringEnum<PhoneTypeUserPhoneConfig>
{
    private PhoneTypeUserPhoneConfig(string value) : base(value)
    {
    }

    public static readonly PhoneTypeUserPhoneConfig SoftPhone = new("SOFT_PHONE");

    public static readonly PhoneTypeUserPhoneConfig DeskPhone = new("DESK_PHONE");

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
