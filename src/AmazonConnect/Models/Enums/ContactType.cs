using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The contact type used for engagement. For example: HomePhoneNumber, PersonalEmailAddress.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContactType>))]
public sealed class ContactType : OpenStringEnum<ContactType>
{
    private ContactType(string value) : base(value)
    {
    }

    public static readonly ContactType PhoneNumber = new("PhoneNumber");

    public static readonly ContactType MobilePhoneNumber = new("MobilePhoneNumber");

    public static readonly ContactType HomePhoneNumber = new("HomePhoneNumber");

    public static readonly ContactType BusinessPhoneNumber = new("BusinessPhoneNumber");

    public static readonly ContactType EmailAddress = new("EmailAddress");

    public static readonly ContactType PersonalEmailAddress = new("PersonalEmailAddress");

    public static readonly ContactType BusinessEmailAddress = new("BusinessEmailAddress");

    public TResult Match<TResult>(Func<TResult> onPhoneNumber,
        Func<TResult> onMobilePhoneNumber,
        Func<TResult> onHomePhoneNumber,
        Func<TResult> onBusinessPhoneNumber,
        Func<TResult> onEmailAddress,
        Func<TResult> onPersonalEmailAddress,
        Func<TResult> onBusinessEmailAddress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PhoneNumber => onPhoneNumber(),
            _ when this == MobilePhoneNumber => onMobilePhoneNumber(),
            _ when this == HomePhoneNumber => onHomePhoneNumber(),
            _ when this == BusinessPhoneNumber => onBusinessPhoneNumber(),
            _ when this == EmailAddress => onEmailAddress(),
            _ when this == PersonalEmailAddress => onPersonalEmailAddress(),
            _ when this == BusinessEmailAddress => onBusinessEmailAddress(),
            _ => otherwise(Value)
        };

    public void Match(Action onPhoneNumber,
        Action onMobilePhoneNumber,
        Action onHomePhoneNumber,
        Action onBusinessPhoneNumber,
        Action onEmailAddress,
        Action onPersonalEmailAddress,
        Action onBusinessEmailAddress,
        Action<string> otherwise)
    {
        if (this == PhoneNumber) onPhoneNumber();
        else if (this == MobilePhoneNumber) onMobilePhoneNumber();
        else if (this == HomePhoneNumber) onHomePhoneNumber();
        else if (this == BusinessPhoneNumber) onBusinessPhoneNumber();
        else if (this == EmailAddress) onEmailAddress();
        else if (this == PersonalEmailAddress) onPersonalEmailAddress();
        else if (this == BusinessEmailAddress) onBusinessEmailAddress();
        else otherwise(Value);
    }
}
