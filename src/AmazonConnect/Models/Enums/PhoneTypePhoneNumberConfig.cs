using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The phone type. Valid values: SOFT_PHONE, DESK_PHONE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PhoneTypePhoneNumberConfig>))]
public sealed class PhoneTypePhoneNumberConfig : OpenStringEnum<PhoneTypePhoneNumberConfig>
{
    private PhoneTypePhoneNumberConfig(string value) : base(value)
    {
    }

    public static readonly PhoneTypePhoneNumberConfig SoftPhone = new("SOFT_PHONE");

    public static readonly PhoneTypePhoneNumberConfig DeskPhone = new("DESK_PHONE");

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
